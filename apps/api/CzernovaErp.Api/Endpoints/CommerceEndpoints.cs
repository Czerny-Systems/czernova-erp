// ============================================================================
// Purpose: Purchasing, sales, and warehouse routes (/api/v1).
//          POST orders/POs/shipments honor Idempotency-Key; sales orders are
//          credit-checked and shipments cannot ship more than ordered.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Domain;
using CzernovaErp.Api.Dtos;
using CzernovaErp.Api.Services;
using CzernovaErp.Api.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

// ===== Core Logic =====
namespace CzernovaErp.Api.Endpoints;

public static class CommerceEndpoints
{
    public static void MapPurchasing(this RouteGroupBuilder api)
    {
        api.MapGet("/suppliers", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Suppliers.OrderBy(s => s.Name), ctx)))
            .WithTags("Purchasing");

        api.MapPost("/suppliers", (SupplierCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Name, "name").Email(req.Email, "email")
                .Check(req.LeadTimeDays >= 0, "leadTimeDays must not be negative.");
            if (validation.ToProblem() is { } problem) return problem;
            var id = store.NextNumber("SUP");
            var supplier = new Supplier
            {
                Id = id, Code = id, Name = req.Name.Trim(), Contact = req.Contact ?? "",
                Email = req.Email ?? "", Phone = req.Phone ?? "", City = req.City ?? "",
                LeadTimeDays = req.LeadTimeDays, Rating = 0m, Status = "Active",
            };
            lock (store.Sync) store.Suppliers.Add(supplier);
            EndpointHelpers.Audit(store, ctx, "create", "Supplier", supplier.Id);
            return Results.Created($"/api/v1/suppliers/{supplier.Id}", supplier);
        }).WithTags("Purchasing");

        api.MapGet("/suppliers/{id}/scorecard", (string id, IErpStore store) =>
        {
            var supplier = store.Suppliers.FirstOrDefault(s => s.Id == id);
            if (supplier is null) return Problems.NotFound("Supplier", id);
            var orders = store.PurchaseOrders.Where(po => po.SupplierId == id).ToList();
            var received = orders.Count(po => po.Status is "Received" or "Closed");
            var onTimePercent = orders.Count == 0 ? 100m : (decimal)received / orders.Count * 100m;
            var qualityPercent = Math.Clamp(supplier.Rating / 5m * 100m, 0m, 100m);
            var score = SupplierScorecard.Score(qualityPercent, onTimePercent, 82m);
            return Results.Ok(new
            {
                supplier.Id, supplier.Name, supplier.Rating, supplier.LeadTimeDays,
                PurchaseOrders = orders.Count,
                Spend = orders.Sum(po => po.Total),
                QualityPercent = Math.Round(qualityPercent, 1),
                OnTimePercent = Math.Round(onTimePercent, 1),
                Score = score, Grade = SupplierScorecard.Grade(score),
            });
        }).WithTags("Purchasing");

        api.MapGet("/rfqs", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Rfqs, ctx))).WithTags("Purchasing");

        api.MapPost("/rfqs", (RfqCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Check(store.Suppliers.Any(s => s.Id == req.SupplierId), $"Supplier '{req.SupplierId}' does not exist.")
                .Check(store.Items.Any(i => i.Id == req.ItemId), $"Item '{req.ItemId}' does not exist.")
                .Positive(req.Quantity, "quantity");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("RFQ");
            var rfq = new Rfq
            {
                Id = number, Number = number, SupplierId = req.SupplierId, ItemId = req.ItemId,
                Quantity = req.Quantity, Status = "Open", DueDate = req.DueDate ?? "",
            };
            lock (store.Sync) store.Rfqs.Add(rfq);
            EndpointHelpers.Audit(store, ctx, "create", "Rfq", rfq.Id);
            return Results.Created($"/api/v1/rfqs/{rfq.Id}", rfq);
        }).WithTags("Purchasing");

        api.MapGet("/purchase-orders", (IErpStore store, HttpContext ctx, string? status) =>
        {
            IEnumerable<PurchaseOrder> query = store.PurchaseOrders;
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);
            return Results.Ok(EndpointHelpers.Page(query.OrderByDescending(p => p.OrderDate), ctx));
        }).WithTags("Purchasing");

        api.MapPost("/purchase-orders", (PurchaseOrderCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            if (EndpointHelpers.IdempotentReplay<PurchaseOrder>(store, ctx, "purchase-orders",
                    id => store.PurchaseOrders.FirstOrDefault(p => p.Id == id)) is { } replay)
                return replay;
            var validation = new Validator()
                .Check(store.Suppliers.Any(s => s.Id == req.SupplierId), $"Supplier '{req.SupplierId}' does not exist.")
                .Check(req.Lines is { Count: > 0 }, "A purchase order needs at least one line.")
                .Check(req.Lines is null || req.Lines.All(l => l.Quantity > 0 && l.UnitPrice >= 0),
                    "Line quantities must be positive and prices non-negative.")
                .Check(req.Lines is null || req.Lines.All(l => store.Items.Any(i => i.Id == l.ItemId)),
                    "Every line item must exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("PO");
            var order = new PurchaseOrder
            {
                Id = number, Number = number, SupplierId = req.SupplierId, Status = "Open",
                OrderDate = EndpointHelpers.Today(), DueDate = req.DueDate ?? "", Lines = req.Lines,
            };
            lock (store.Sync) store.PurchaseOrders.Add(order);
            EndpointHelpers.RememberIdempotency(store, ctx, "purchase-orders", order.Id);
            EndpointHelpers.Audit(store, ctx, "create", "PurchaseOrder", order.Id, $"total {order.Total}");
            // Large POs route into the approval queue automatically.
            if (order.Total > ApprovalFlow.ManagerLimit)
            {
                lock (store.Sync)
                {
                    store.Approvals.Add(new Approval
                    {
                        Type = "PurchaseOrder",
                        Title = $"Approve {order.Number} ({order.Total:C})",
                        RequestedBy = EndpointHelpers.Actor(ctx),
                        Amount = order.Total, Status = "Pending",
                        RequiredRole = ApprovalFlow.RequiredRoleFor(order.Total),
                    });
                }
            }
            return Results.Created($"/api/v1/purchase-orders/{order.Id}", order);
        }).WithTags("Purchasing");

        api.MapPost("/purchase-orders/{id}/receive", (string id, ReceiveRequest req, IErpStore store, HttpContext ctx) =>
        {
            var order = store.PurchaseOrders.FirstOrDefault(p => p.Id == id);
            if (order is null) return Problems.NotFound("PurchaseOrder", id);
            if (order.Status is "Received" or "Closed" or "Cancelled")
                return Problems.Conflict($"Purchase order is {order.Status} and cannot be received.");
            lock (store.Sync)
            {
                foreach (var line in order.Lines)
                {
                    var receiveQty = req.Lines?.FirstOrDefault(l => l.ItemId == line.ItemId)?.Quantity
                                     ?? line.Quantity - line.ReceivedQuantity;
                    receiveQty = Math.Clamp(receiveQty, 0m, line.Quantity - line.ReceivedQuantity);
                    if (receiveQty <= 0) continue;
                    line.ReceivedQuantity += receiveQty;
                    var item = store.Items.FirstOrDefault(i => i.Id == line.ItemId);
                    if (item is not null) item.OnHand += receiveQty;
                }
                order.Status = order.Lines.All(l => l.ReceivedQuantity >= l.Quantity)
                    ? "Received" : "PartiallyReceived";
                order.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "receive", "PurchaseOrder", order.Id, order.Status);
            return Results.Ok(order);
        }).WithTags("Purchasing");
    }

    public static void MapSales(this RouteGroupBuilder api)
    {
        api.MapGet("/customers", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Customers.OrderBy(c => c.Name), ctx)))
            .WithTags("Sales");

        api.MapPost("/customers", (CustomerCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Name, "name").Email(req.Email, "email")
                .NonNegative(req.CreditLimit, "creditLimit");
            if (validation.ToProblem() is { } problem) return problem;
            var id = store.NextNumber("CUS");
            var customer = new Customer
            {
                Id = id, Code = id, Name = req.Name.Trim(), Contact = req.Contact ?? "",
                Email = req.Email ?? "", Phone = req.Phone ?? "", City = req.City ?? "",
                CreditLimit = req.CreditLimit, Balance = 0m, Status = "Active",
            };
            lock (store.Sync) store.Customers.Add(customer);
            EndpointHelpers.Audit(store, ctx, "create", "Customer", customer.Id);
            return Results.Created($"/api/v1/customers/{customer.Id}", customer);
        }).WithTags("Sales");

        api.MapGet("/quotes", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Quotes, ctx))).WithTags("Sales");

        api.MapPost("/quotes", (QuoteCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Check(store.Customers.Any(c => c.Id == req.CustomerId), $"Customer '{req.CustomerId}' does not exist.")
                .Check(req.Lines is { Count: > 0 }, "A quote needs at least one line.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("QT");
            var quote = new Quote
            {
                Id = number, Number = number, CustomerId = req.CustomerId, Status = "Draft",
                ValidUntil = req.ValidUntil ?? "", Lines = req.Lines,
            };
            lock (store.Sync) store.Quotes.Add(quote);
            EndpointHelpers.Audit(store, ctx, "create", "Quote", quote.Id);
            return Results.Created($"/api/v1/quotes/{quote.Id}", quote);
        }).WithTags("Sales");

        api.MapGet("/sales-orders", (IErpStore store, HttpContext ctx, string? status) =>
        {
            IEnumerable<SalesOrder> query = store.SalesOrders;
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(s => s.Status == status);
            return Results.Ok(EndpointHelpers.Page(query.OrderByDescending(s => s.OrderDate), ctx));
        }).WithTags("Sales");

        api.MapPost("/sales-orders", (SalesOrderCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            if (EndpointHelpers.IdempotentReplay<SalesOrder>(store, ctx, "sales-orders",
                    id => store.SalesOrders.FirstOrDefault(s => s.Id == id)) is { } replay)
                return replay;
            var customer = store.Customers.FirstOrDefault(c => c.Id == req.CustomerId);
            if (customer is null) return Problems.NotFound("Customer", req.CustomerId);
            if (customer.Status == "CreditHold")
                return Problems.Conflict($"Customer {customer.Name} is on credit hold.");
            var validation = new Validator()
                .Check(req.Lines is { Count: > 0 }, "A sales order needs at least one line.")
                .Check(req.Lines is null || req.Lines.All(l => l.Quantity > 0 && l.UnitPrice >= 0),
                    "Line quantities must be positive and prices non-negative.")
                .Check(req.Lines is null || req.Lines.All(l => store.Items.Any(i => i.Id == l.ItemId)),
                    "Every line item must exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var total = OrderMath.Subtotal(req.Lines.Select(l => (l.Quantity, l.UnitPrice)));
            if (!OrderMath.WithinCreditLimit(customer.Balance, total, customer.CreditLimit))
                return Problems.Conflict(
                    $"Order total {total:C} would exceed the customer's credit limit {customer.CreditLimit:C}.");
            var number = store.NextNumber("SO");
            var order = new SalesOrder
            {
                Id = number, Number = number, CustomerId = req.CustomerId, Status = "Open",
                OrderDate = EndpointHelpers.Today(), DueDate = req.DueDate ?? "", Lines = req.Lines,
            };
            lock (store.Sync)
            {
                store.SalesOrders.Add(order);
                customer.Balance += total;
                foreach (var line in order.Lines)
                {
                    var item = store.Items.First(i => i.Id == line.ItemId);
                    item.Allocated += Math.Min(line.Quantity, Math.Max(0m, item.Available));
                }
                store.PickLists.Add(new PickList
                {
                    Id = store.NextNumber("PICK"), Number = order.Number.Replace("SO", "PICK"),
                    SalesOrderId = order.Id, Status = "Open",
                    Lines = new List<OrderLine>(order.Lines),
                });
            }
            EndpointHelpers.RememberIdempotency(store, ctx, "sales-orders", order.Id);
            EndpointHelpers.Audit(store, ctx, "create", "SalesOrder", order.Id, $"total {total}");
            return Results.Created($"/api/v1/sales-orders/{order.Id}", order);
        }).WithTags("Sales");

        api.MapGet("/sales/atp/{itemId}", (string itemId, IErpStore store, string? date) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == itemId);
            if (item is null) return Problems.NotFound("Item", itemId);
            var promiseDate = DateTime.TryParse(date, out var parsed) ? parsed : DateTime.UtcNow.AddDays(30);
            var receipts = store.PurchaseOrders
                .Where(po => po.Status is "Open" or "PartiallyReceived")
                .SelectMany(po => po.Lines.Where(l => l.ItemId == itemId)
                    .Select(l => (DueDate: DateTime.TryParse(po.DueDate, out var due) ? due : DateTime.UtcNow,
                                  Quantity: l.Quantity - l.ReceivedQuantity)))
                .ToList();
            var productionReceipts = store.WorkOrders
                .Where(wo => wo.ItemId == itemId && wo.Status is "Planned" or "Released" or "InProgress")
                .Select(wo => (DueDate: DateTime.TryParse(wo.DueDate, out var due) ? due : DateTime.UtcNow,
                               Quantity: wo.Quantity - wo.CompletedQuantity));
            receipts.AddRange(productionReceipts);
            var atp = InventoryMath.AvailableToPromise(item.OnHand, item.Allocated, receipts, promiseDate);
            return Results.Ok(new
            {
                item.Id, item.Sku, item.OnHand, item.Allocated,
                ScheduledReceipts = receipts.Where(r => r.DueDate <= promiseDate).Sum(r => r.Quantity),
                PromiseDate = promiseDate.ToString("yyyy-MM-dd"),
                AvailableToPromise = atp,
            });
        }).WithTags("Sales");

        api.MapGet("/shipments", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Shipments.OrderByDescending(s => s.ShipDate), ctx)))
            .WithTags("Sales");

        api.MapPost("/shipments", (ShipmentCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            if (EndpointHelpers.IdempotentReplay<Shipment>(store, ctx, "shipments",
                    id => store.Shipments.FirstOrDefault(s => s.Id == id)) is { } replay)
                return replay;
            var order = store.SalesOrders.FirstOrDefault(s => s.Id == req.SalesOrderId);
            if (order is null) return Problems.NotFound("SalesOrder", req.SalesOrderId);
            if (order.Status is "Shipped" or "Closed" or "Cancelled")
                return Problems.Conflict($"Sales order is {order.Status} and cannot ship again.");
            // Stock truth: never ship more than physically on hand.
            foreach (var line in order.Lines)
            {
                var item = store.Items.First(i => i.Id == line.ItemId);
                var toShip = line.Quantity - line.ShippedQuantity;
                if (toShip > item.OnHand)
                    return Problems.Unprocessable(
                        $"Insufficient stock of {item.Sku}: need {toShip}, on hand {item.OnHand}.");
            }
            var number = store.NextNumber("SHP");
            var shipment = new Shipment
            {
                Id = number, Number = number, SalesOrderId = order.Id, CustomerId = order.CustomerId,
                Carrier = req.Carrier ?? "Granite Freight",
                TrackingNumber = $"TRK{DateTime.UtcNow:yyyyMMdd}{number[^4..]}",
                Status = "Shipped", ShipDate = EndpointHelpers.Today(),
                Lines = new List<OrderLine>(order.Lines),
            };
            lock (store.Sync)
            {
                foreach (var line in order.Lines)
                {
                    var item = store.Items.First(i => i.Id == line.ItemId);
                    var toShip = line.Quantity - line.ShippedQuantity;
                    item.OnHand -= toShip;
                    item.Allocated = Math.Max(0m, item.Allocated - toShip);
                    line.ShippedQuantity = line.Quantity;
                }
                order.Status = "Shipped";
                order.UpdatedAt = DateTime.UtcNow;
                store.Shipments.Add(shipment);
            }
            EndpointHelpers.RememberIdempotency(store, ctx, "shipments", shipment.Id);
            EndpointHelpers.Audit(store, ctx, "ship", "Shipment", shipment.Id, order.Number);
            return Results.Created($"/api/v1/shipments/{shipment.Id}", shipment);
        }).WithTags("Sales");
    }

    public static void MapWarehouse(this RouteGroupBuilder api)
    {
        api.MapGet("/warehouse/pick-lists", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.PickLists, ctx))).WithTags("Warehouse");

        api.MapPost("/warehouse/pick", (PickRequest req, IErpStore store, HttpContext ctx) =>
        {
            var pickList = store.PickLists.FirstOrDefault(p => p.Id == req.PickListId);
            if (pickList is null) return Problems.NotFound("PickList", req.PickListId);
            if (pickList.Status is "Picked" or "Packed")
                return Problems.Conflict($"Pick list is already {pickList.Status}.");
            lock (store.Sync) pickList.Status = "Picked";
            EndpointHelpers.Audit(store, ctx, "pick", "PickList", pickList.Id);
            return Results.Ok(pickList);
        }).WithTags("Warehouse");

        api.MapPost("/warehouse/pack", (PackRequest req, IErpStore store, HttpContext ctx) =>
        {
            var shipment = store.Shipments.FirstOrDefault(s => s.Id == req.ShipmentId);
            if (shipment is null) return Problems.NotFound("Shipment", req.ShipmentId);
            lock (store.Sync)
            {
                if (shipment.Status == "Pending") shipment.Status = "Packed";
                var pickList = store.PickLists.FirstOrDefault(p => p.SalesOrderId == shipment.SalesOrderId);
                if (pickList is not null) pickList.Status = "Packed";
            }
            EndpointHelpers.Audit(store, ctx, "pack", "Shipment", shipment.Id);
            return Results.Ok(shipment);
        }).WithTags("Warehouse");

        api.MapGet("/warehouse/carriers", (IErpStore store)
            => Results.Ok(store.Carriers)).WithTags("Warehouse");
    }
}
