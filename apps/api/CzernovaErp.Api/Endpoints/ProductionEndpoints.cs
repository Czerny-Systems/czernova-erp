// ============================================================================
// Purpose: Production, shop-floor, and quality routes (/api/v1).
//          Release/consumption/scrap enforce stock and status truth.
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

public static class ProductionEndpoints
{
    public static void MapProduction(this RouteGroupBuilder api)
    {
        api.MapGet("/work-orders", (IErpStore store, HttpContext ctx, string? status) =>
        {
            IEnumerable<WorkOrder> query = store.WorkOrders;
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(w => w.Status == status);
            return Results.Ok(EndpointHelpers.Page(query.OrderBy(w => w.DueDate), ctx));
        }).WithTags("Production");

        api.MapPost("/work-orders", (WorkOrderCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.ItemId, "itemId").Positive(req.Quantity, "quantity")
                .Check(store.Items.Any(i => i.Id == req.ItemId), $"Item '{req.ItemId}' does not exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("WO");
            var order = new WorkOrder
            {
                Id = number, Number = number, ItemId = req.ItemId, Quantity = req.Quantity,
                Status = "Planned", Priority = req.Priority ?? "Normal",
                StartDate = EndpointHelpers.Today(), DueDate = req.DueDate ?? "",
                WorkCenterId = req.WorkCenterId ?? "WC-06", Plant = req.Plant ?? "Derry Plant",
            };
            lock (store.Sync) store.WorkOrders.Add(order);
            EndpointHelpers.Audit(store, ctx, "create", "WorkOrder", order.Id);
            return Results.Created($"/api/v1/work-orders/{order.Id}", order);
        }).WithTags("Production");

        api.MapGet("/work-orders/{id}", (string id, IErpStore store) =>
        {
            var order = store.WorkOrders.FirstOrDefault(w => w.Id == id);
            return order is null ? Problems.NotFound("WorkOrder", id) : Results.Ok(order);
        }).WithTags("Production");

        api.MapPut("/work-orders/{id}", (string id, WorkOrderUpdateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var order = store.WorkOrders.FirstOrDefault(w => w.Id == id);
            if (order is null) return Problems.NotFound("WorkOrder", id);
            var validation = new Validator()
                .OneOf(req.Status, "status", "Planned", "Released", "InProgress", "Completed", "OnHold")
                .Check(req.CompletedQuantity is null || req.CompletedQuantity <= order.Quantity,
                    "completedQuantity cannot exceed the work-order quantity.");
            if (validation.ToProblem() is { } problem) return problem;
            lock (store.Sync)
            {
                if (req.Status is not null) order.Status = req.Status;
                if (req.CompletedQuantity is not null) order.CompletedQuantity = req.CompletedQuantity.Value;
                if (req.Priority is not null) order.Priority = req.Priority;
                if (req.DueDate is not null) order.DueDate = req.DueDate;
                order.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "update", "WorkOrder", order.Id, order.Status);
            return Results.Ok(order);
        }).WithTags("Production");

        api.MapPost("/work-orders/{id}/release", (string id, IErpStore store, HttpContext ctx) =>
        {
            var order = store.WorkOrders.FirstOrDefault(w => w.Id == id);
            if (order is null) return Problems.NotFound("WorkOrder", id);
            if (order.Status != "Planned")
                return Problems.Conflict($"Only a Planned work order can be released (current: {order.Status}).");
            // Material availability check against the active BOM.
            var bom = store.Boms.FirstOrDefault(b => b.ItemId == order.ItemId && b.Status == "Active");
            var shortages = new List<object>();
            if (bom is not null)
            {
                foreach (var line in bom.Lines)
                {
                    var component = store.Items.FirstOrDefault(i => i.Id == line.ItemId);
                    if (component is null) continue;
                    var needed = MrpCalculator.ComponentDemand(order.Quantity, line.Quantity, line.ScrapPercent);
                    var shortage = MrpCalculator.Shortage(needed, component.OnHand, component.Allocated);
                    if (shortage > 0)
                        shortages.Add(new { component.Sku, Needed = Math.Round(needed, 2), Available = component.Available, Shortage = Math.Round(shortage, 2) });
                }
            }
            lock (store.Sync)
            {
                order.Status = "Released";
                order.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "release", "WorkOrder", order.Id,
                shortages.Count == 0 ? "materials available" : $"{shortages.Count} material shortages");
            return Results.Ok(new { WorkOrder = order, MaterialShortages = shortages });
        }).WithTags("Production");

        api.MapGet("/routings", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Routings, ctx))).WithTags("Production");

        api.MapGet("/capacity", (IErpStore store) =>
            Results.Ok(store.WorkCenters.Select(wc =>
            {
                var required = store.WorkOrders
                    .Where(wo => wo.WorkCenterId == wc.Id && wo.Status is "Released" or "InProgress" or "Planned")
                    .Sum(wo => CapacityCalculator.RequiredHours(30m, 8m, wo.Quantity - wo.CompletedQuantity, wc.Efficiency));
                return new
                {
                    wc.Id, wc.Code, wc.Name, wc.Plant, wc.CapacityHoursPerWeek, wc.Efficiency,
                    RequiredHours = Math.Round(required, 1),
                    LoadPercent = Math.Round(CapacityCalculator.LoadPercent(required, wc.CapacityHoursPerWeek), 1),
                    Overloaded = CapacityCalculator.IsOverloaded(required, wc.CapacityHoursPerWeek),
                    OpenWorkOrders = store.WorkOrders.Count(wo => wo.WorkCenterId == wc.Id
                        && wo.Status is "Released" or "InProgress" or "Planned"),
                };
            }).ToList())).WithTags("Production");

        api.MapGet("/schedule", (IErpStore store) =>
            Results.Ok(store.WorkOrders
                .Where(wo => wo.Status is "Planned" or "Released" or "InProgress" or "OnHold")
                .OrderBy(wo => wo.DueDate)
                .Select(wo => new
                {
                    wo.Id, wo.Number, wo.ItemId,
                    Sku = store.Items.FirstOrDefault(i => i.Id == wo.ItemId)?.Sku ?? "",
                    wo.WorkCenterId, wo.StartDate, wo.DueDate, wo.Status, wo.Priority,
                    wo.Quantity, wo.CompletedQuantity,
                    PercentComplete = wo.Quantity <= 0 ? 0m : Math.Round(wo.CompletedQuantity / wo.Quantity * 100m, 1),
                }).ToList())).WithTags("Production");
    }

    public static void MapShopfloor(this RouteGroupBuilder api)
    {
        api.MapPost("/shopfloor/clock", (ClockRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.EmployeeId, "employeeId")
                .OneOf(req.Type, "type", "ClockIn", "ClockOut")
                .Check(store.Employees.Any(e => e.Id == req.EmployeeId), $"Employee '{req.EmployeeId}' does not exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var clockEvent = new ClockEvent
            {
                EmployeeId = req.EmployeeId, WorkOrderId = req.WorkOrderId ?? "",
                Type = req.Type, Timestamp = DateTime.UtcNow,
            };
            lock (store.Sync) store.ClockEvents.Add(clockEvent);
            EndpointHelpers.Audit(store, ctx, "clock", "Employee", req.EmployeeId, req.Type);
            return Results.Created("/api/v1/shopfloor/clock", clockEvent);
        }).WithTags("Shopfloor");

        api.MapPost("/shopfloor/consumption", (ConsumptionRequest req, IErpStore store, HttpContext ctx) =>
        {
            var order = store.WorkOrders.FirstOrDefault(w => w.Id == req.WorkOrderId);
            if (order is null) return Problems.NotFound("WorkOrder", req.WorkOrderId);
            var item = store.Items.FirstOrDefault(i => i.Id == req.ItemId);
            if (item is null) return Problems.NotFound("Item", req.ItemId);
            var validation = new Validator().Positive(req.Quantity, "quantity");
            if (validation.ToProblem() is { } problem) return problem;
            lock (store.Sync)
            {
                try { item.OnHand = InventoryMath.Adjust(item.OnHand, -req.Quantity); }
                catch (InvalidOperationException ex) { return Problems.Unprocessable(ex.Message); }
                if (order.Status == "Released") order.Status = "InProgress";
                item.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "consume", "WorkOrder", order.Id, $"{req.Quantity} x {item.Sku}");
            return Results.Ok(new { WorkOrderId = order.Id, item.Sku, RemainingOnHand = item.OnHand });
        }).WithTags("Shopfloor");

        api.MapPost("/shopfloor/scrap", (ScrapRequest req, IErpStore store, HttpContext ctx) =>
        {
            var order = store.WorkOrders.FirstOrDefault(w => w.Id == req.WorkOrderId);
            if (order is null) return Problems.NotFound("WorkOrder", req.WorkOrderId);
            var validation = new Validator()
                .Positive(req.Quantity, "quantity")
                .Check(order.CompletedQuantity + order.ScrapQuantity + req.Quantity <= order.Quantity,
                    "Scrap plus completed quantity cannot exceed the work-order quantity.");
            if (validation.ToProblem() is { } problem) return problem;
            lock (store.Sync)
            {
                order.ScrapQuantity += req.Quantity;
                order.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "scrap", "WorkOrder", order.Id, $"{req.Quantity} {req.Reason}");
            return Results.Ok(order);
        }).WithTags("Shopfloor");

        api.MapGet("/shopfloor/downtime", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Downtime.OrderByDescending(d => d.Date), ctx)))
            .WithTags("Shopfloor");

        api.MapGet("/shopfloor/oee", (IErpStore store) =>
            Results.Ok(store.WorkCenters.Select(wc =>
            {
                var downtime = store.Downtime.Where(d => d.WorkCenterId == wc.Id).Sum(d => d.Minutes);
                var orders = store.WorkOrders.Where(wo => wo.WorkCenterId == wc.Id).ToList();
                var totalUnits = orders.Sum(wo => wo.CompletedQuantity + wo.ScrapQuantity);
                var goodUnits = orders.Sum(wo => wo.CompletedQuantity);
                const decimal plannedMinutes = 5m * 16m * 60m; // two shifts, five days (demo week)
                var availability = OeeCalculator.Availability(plannedMinutes, downtime);
                var performance = OeeCalculator.Performance(8m, totalUnits, Math.Max(1m, plannedMinutes - downtime));
                var quality = OeeCalculator.Quality(goodUnits, totalUnits);
                return new
                {
                    wc.Id, wc.Code, wc.Name,
                    Availability = Math.Round(availability * 100m, 1),
                    Performance = Math.Round(performance * 100m, 1),
                    Quality = Math.Round(quality * 100m, 1),
                    Oee = Math.Round(OeeCalculator.Oee(availability, performance, quality) * 100m, 1),
                    DowntimeMinutes = downtime,
                };
            }).ToList())).WithTags("Shopfloor");
    }

    public static void MapQuality(this RouteGroupBuilder api)
    {
        api.MapGet("/inspections", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Inspections.OrderByDescending(i => i.Date), ctx)))
            .WithTags("Quality");

        api.MapPost("/inspections", (InspectionCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.ItemId, "itemId")
                .Check(store.Items.Any(i => i.Id == req.ItemId), $"Item '{req.ItemId}' does not exist.")
                .Check(req.SampleSize > 0, "sampleSize must be greater than zero.")
                .Check(req.Defects >= 0 && req.Defects <= req.SampleSize, "defects must be between 0 and sampleSize.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("INS");
            var inspection = new Inspection
            {
                Id = number, Number = number, ItemId = req.ItemId,
                Type = req.Type ?? "Incoming", Inspector = req.Inspector ?? EndpointHelpers.Actor(ctx),
                SampleSize = req.SampleSize, Defects = req.Defects,
                Result = SpcCalculator.DefectRatePercent(req.Defects, req.SampleSize) > 5m ? "Fail" : "Pass",
                Date = EndpointHelpers.Today(), Status = "Closed",
            };
            lock (store.Sync) store.Inspections.Add(inspection);
            EndpointHelpers.Audit(store, ctx, "create", "Inspection", inspection.Id, inspection.Result);
            return Results.Created($"/api/v1/inspections/{inspection.Id}", inspection);
        }).WithTags("Quality");

        api.MapGet("/ncrs", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Ncrs.OrderByDescending(n => n.Date), ctx)))
            .WithTags("Quality");

        api.MapPost("/ncrs", (NcrCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Title, "title").Required(req.ItemId, "itemId")
                .OneOf(req.Severity, "severity", "Minor", "Major", "Critical")
                .NonNegative(req.QuantityAffected, "quantityAffected");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("NCR");
            var ncr = new Ncr
            {
                Id = number, Number = number, ItemId = req.ItemId, Title = req.Title,
                Severity = req.Severity ?? "Major", Status = "Open",
                QuantityAffected = req.QuantityAffected, Date = EndpointHelpers.Today(),
                Owner = req.Owner ?? EndpointHelpers.Actor(ctx),
            };
            lock (store.Sync) store.Ncrs.Add(ncr);
            EndpointHelpers.Audit(store, ctx, "create", "Ncr", ncr.Id, ncr.Severity);
            return Results.Created($"/api/v1/ncrs/{ncr.Id}", ncr);
        }).WithTags("Quality");

        api.MapGet("/capas", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Capas, ctx))).WithTags("Quality");

        api.MapPost("/capas", (CapaCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Title, "title").Required(req.NcrId, "ncrId")
                .Check(store.Ncrs.Any(n => n.Id == req.NcrId), $"NCR '{req.NcrId}' does not exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("CAPA");
            var capa = new Capa
            {
                Id = number, Number = number, NcrId = req.NcrId, Title = req.Title,
                Status = "Open", Owner = req.Owner ?? EndpointHelpers.Actor(ctx),
                DueDate = req.DueDate ?? "", Action = req.Action ?? "",
            };
            lock (store.Sync) store.Capas.Add(capa);
            EndpointHelpers.Audit(store, ctx, "create", "Capa", capa.Id);
            return Results.Created($"/api/v1/capas/{capa.Id}", capa);
        }).WithTags("Quality");

        api.MapGet("/quality/spc/{itemId}", (string itemId, IErpStore store) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == itemId);
            if (item is null) return Problems.NotFound("Item", itemId);
            // Deterministic demo measurement series around a nominal dimension.
            var samples = Enumerable.Range(0, 30)
                .Select(i => 25.0 + Math.Sin(i * 1.7) * 0.04 + (i % 5 - 2) * 0.008)
                .ToList();
            var mean = SpcCalculator.Mean(samples);
            var sigma = SpcCalculator.StandardDeviation(samples);
            var (upper, lower) = SpcCalculator.ControlLimits(samples);
            return Results.Ok(new
            {
                ItemId = item.Id, item.Sku,
                Characteristic = "Critical dimension (mm, demo series)",
                Samples = samples.Select(v => Math.Round(v, 4)).ToList(),
                Mean = Math.Round(mean, 4), Sigma = Math.Round(sigma, 4),
                UpperControlLimit = Math.Round(upper, 4),
                LowerControlLimit = Math.Round(lower, 4),
                UpperSpecLimit = 25.15, LowerSpecLimit = 24.85,
                Cp = Math.Round(SpcCalculator.Cp(25.15, 24.85, sigma), 2),
                Cpk = Math.Round(SpcCalculator.Cpk(25.15, 24.85, mean, sigma), 2),
                OutOfControlPoints = samples.Count(v => SpcCalculator.IsOutOfControl(v, samples)),
            });
        }).WithTags("Quality");

        api.MapGet("/quality/certificates", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Certificates, ctx))).WithTags("Quality");
    }
}
