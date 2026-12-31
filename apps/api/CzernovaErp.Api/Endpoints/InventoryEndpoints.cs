// ============================================================================
// Purpose: Inventory, BOM, and MRP routes (/api/v1). Backend owns stock truth:
//          adjustments and cycle counts can never drive on-hand negative.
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

public static class InventoryEndpoints
{
    public static void MapInventory(this RouteGroupBuilder api)
    {
        api.MapGet("/items", (IErpStore store, HttpContext ctx, string? q, string? type) =>
        {
            IEnumerable<Item> query = store.Items;
            if (!string.IsNullOrWhiteSpace(type)) query = query.Where(i => i.Type == type);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(i => i.Sku.Contains(q, StringComparison.OrdinalIgnoreCase)
                                      || i.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
            return Results.Ok(EndpointHelpers.Page(query.OrderBy(i => i.Sku), ctx));
        }).WithTags("Inventory");

        api.MapPost("/items", (ItemCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Sku, "sku").Required(req.Name, "name")
                .NonNegative(req.UnitCost, "unitCost").NonNegative(req.OnHand, "onHand")
                .OneOf(req.Type, "type", "Raw", "Wip", "Finished")
                .Check(!store.Items.Any(i => i.Sku.Equals(req.Sku, StringComparison.OrdinalIgnoreCase)),
                    $"SKU '{req.Sku}' already exists.");
            if (validation.ToProblem() is { } problem) return problem;
            var item = new Item
            {
                Id = store.NextNumber("ITM"),
                Sku = req.Sku.Trim(), Name = req.Name.Trim(),
                Description = req.Description ?? "", Category = req.Category ?? "General",
                Type = req.Type ?? "Raw", Uom = req.Uom ?? "EA",
                UnitCost = req.UnitCost, Price = req.Price, OnHand = req.OnHand,
                SafetyStock = req.SafetyStock, LeadTimeDays = req.LeadTimeDays,
                SupplierId = req.SupplierId ?? "", Plant = req.Plant ?? "Derry Plant",
                ReorderPoint = req.SafetyStock,
            };
            lock (store.Sync) store.Items.Add(item);
            EndpointHelpers.Audit(store, ctx, "create", "Item", item.Id, item.Sku);
            return Results.Created($"/api/v1/items/{item.Id}", item);
        }).WithTags("Inventory");

        api.MapGet("/items/{id}", (string id, IErpStore store) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == id);
            return item is null ? Problems.NotFound("Item", id) : Results.Ok(item);
        }).WithTags("Inventory");

        api.MapPut("/items/{id}", (string id, ItemUpdateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == id);
            if (item is null) return Problems.NotFound("Item", id);
            lock (store.Sync)
            {
                if (req.Name is not null) item.Name = req.Name;
                if (req.Description is not null) item.Description = req.Description;
                if (req.UnitCost is not null) item.UnitCost = req.UnitCost.Value;
                if (req.Price is not null) item.Price = req.Price.Value;
                if (req.SafetyStock is not null) item.SafetyStock = req.SafetyStock.Value;
                if (req.LeadTimeDays is not null) item.LeadTimeDays = req.LeadTimeDays.Value;
                if (req.Status is not null) item.Status = req.Status;
                item.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "update", "Item", item.Id);
            return Results.Ok(item);
        }).WithTags("Inventory");

        api.MapDelete("/items/{id}", (string id, IErpStore store, HttpContext ctx) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == id);
            if (item is null) return Problems.NotFound("Item", id);
            if (item.OnHand > 0)
                return Problems.Conflict("Item still has stock on hand; adjust to zero before deleting.");
            if (store.Boms.Any(b => b.ItemId == id || b.Lines.Any(l => l.ItemId == id)))
                return Problems.Conflict("Item is referenced by a BOM and cannot be deleted.");
            lock (store.Sync) store.Items.Remove(item);
            EndpointHelpers.Audit(store, ctx, "delete", "Item", id, item.Sku);
            return Results.NoContent();
        }).WithTags("Inventory");

        api.MapGet("/items/{id}/stock", (string id, IErpStore store) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == id);
            if (item is null) return Problems.NotFound("Item", id);
            return Results.Ok(new
            {
                item.Id, item.Sku, item.OnHand, item.Allocated,
                Available = item.Available, item.SafetyStock, item.ReorderPoint,
                item.LocationId, item.Plant,
                Lots = store.Lots.Where(l => l.ItemId == id).ToList(),
            });
        }).WithTags("Inventory");

        api.MapPost("/inventory/adjustments", (AdjustmentRequest req, IErpStore store, HttpContext ctx) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == req.ItemId);
            if (item is null) return Problems.NotFound("Item", req.ItemId);
            var validation = new Validator().Check(req.Delta != 0, "delta must not be zero.");
            if (validation.ToProblem() is { } problem) return problem;
            lock (store.Sync)
            {
                try { item.OnHand = InventoryMath.Adjust(item.OnHand, req.Delta); }
                catch (InvalidOperationException ex) { return Problems.Unprocessable(ex.Message); }
                item.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "adjust", "Item", item.Id, $"{req.Delta} {req.Reason}");
            return Results.Ok(new { item.Id, item.Sku, item.OnHand, Available = item.Available });
        }).WithTags("Inventory");

        api.MapGet("/inventory/locations", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Locations, ctx))).WithTags("Inventory");

        api.MapGet("/inventory/lots", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Lots, ctx))).WithTags("Inventory");

        api.MapPost("/inventory/cycle-counts", (CycleCountRequest req, IErpStore store, HttpContext ctx) =>
        {
            var item = store.Items.FirstOrDefault(i => i.Id == req.ItemId);
            if (item is null) return Problems.NotFound("Item", req.ItemId);
            var validation = new Validator().NonNegative(req.Counted, "counted");
            if (validation.ToProblem() is { } problem) return problem;
            var count = new CycleCount
            {
                Id = store.NextNumber("CC"), Number = store.NextNumber("CCN"),
                ItemId = item.Id, LocationId = req.LocationId ?? item.LocationId,
                Expected = item.OnHand, Counted = req.Counted,
                Status = "Closed", Date = EndpointHelpers.Today(),
            };
            lock (store.Sync)
            {
                store.CycleCounts.Add(count);
                item.OnHand = req.Counted; // counted quantity becomes the truth
                item.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "cycle-count", "Item", item.Id, $"variance {count.Variance}");
            return Results.Created($"/api/v1/inventory/cycle-counts/{count.Id}", count);
        }).WithTags("Inventory");

        api.MapGet("/inventory/abc", (IErpStore store) =>
        {
            var classes = AbcClassifier.Classify(
                store.Items.Select(i => (i.Sku, i.AnnualUsage * i.UnitCost)));
            return Results.Ok(store.Items.Select(i => new
            {
                i.Id, i.Sku, i.Name,
                AnnualUsageValue = i.AnnualUsage * i.UnitCost,
                Class = classes.TryGetValue(i.Sku, out var cls) ? cls : "C",
            }).OrderByDescending(x => x.AnnualUsageValue).ToList());
        }).WithTags("Inventory");

        api.MapGet("/inventory/reorder", (IErpStore store) =>
            Results.Ok(store.Items
                .Where(i => InventoryMath.NeedsReorder(i.OnHand, i.Allocated, i.ReorderPoint))
                .Select(i => new
                {
                    i.Id, i.Sku, i.Name, i.OnHand, i.Allocated, Available = i.Available,
                    i.ReorderPoint, i.SafetyStock, i.LeadTimeDays, i.SupplierId,
                    SuggestedQuantity = MrpCalculator.PlannedOrderQuantity(
                        MrpCalculator.NetRequirement(i.ReorderPoint, i.SafetyStock, i.Available, 0), 10m, 10m),
                }).ToList())).WithTags("Inventory");
    }

    public static void MapBoms(this RouteGroupBuilder api)
    {
        api.MapGet("/boms", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Boms, ctx))).WithTags("BOM");

        api.MapPost("/boms", (BomCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.ItemId, "itemId")
                .Check(store.Items.Any(i => i.Id == req.ItemId), $"Item '{req.ItemId}' does not exist.")
                .Check(req.Lines is { Count: > 0 }, "A BOM needs at least one line.");
            if (validation.ToProblem() is { } problem) return problem;
            var bomsByItem = store.Boms.GroupBy(b => b.ItemId).ToDictionary(g => g.Key, g => g.First());
            foreach (var line in req.Lines)
            {
                if (!store.Items.Any(i => i.Id == line.ItemId))
                    return Problems.Unprocessable($"Component item '{line.ItemId}' does not exist.");
                if (line.Quantity <= 0)
                    return Problems.Unprocessable("Component quantities must be greater than zero.");
                if (BomCostRollup.WouldCreateCycle(req.ItemId, line.ItemId, bomsByItem))
                    return Problems.Conflict("This BOM would create a circular reference.");
            }
            var bom = new Bom
            {
                Id = store.NextNumber("BOM"), ItemId = req.ItemId,
                Revision = req.Revision ?? "A", Status = "Active", Lines = req.Lines,
            };
            lock (store.Sync) store.Boms.Add(bom);
            EndpointHelpers.Audit(store, ctx, "create", "Bom", bom.Id, req.ItemId);
            return Results.Created($"/api/v1/boms/{bom.Id}", bom);
        }).WithTags("BOM");

        api.MapGet("/boms/{id}", (string id, IErpStore store) =>
        {
            var bom = store.Boms.FirstOrDefault(b => b.Id == id);
            return bom is null ? Problems.NotFound("Bom", id) : Results.Ok(bom);
        }).WithTags("BOM");

        api.MapGet("/boms/{id}/where-used", (string id, IErpStore store) =>
        {
            var bom = store.Boms.FirstOrDefault(b => b.Id == id);
            if (bom is null) return Problems.NotFound("Bom", id);
            var parents = store.Boms
                .Where(b => b.Lines.Any(l => l.ItemId == bom.ItemId))
                .Select(b => new
                {
                    b.Id, b.ItemId, b.Revision,
                    ParentSku = store.Items.FirstOrDefault(i => i.Id == b.ItemId)?.Sku ?? "",
                    QuantityPer = b.Lines.First(l => l.ItemId == bom.ItemId).Quantity,
                }).ToList();
            return Results.Ok(parents);
        }).WithTags("BOM");

        api.MapGet("/boms/{id}/cost-rollup", (string id, IErpStore store) =>
        {
            var bom = store.Boms.FirstOrDefault(b => b.Id == id);
            if (bom is null) return Problems.NotFound("Bom", id);
            var itemsById = store.Items.ToDictionary(i => i.Id);
            var bomsByItem = store.Boms.GroupBy(b => b.ItemId).ToDictionary(g => g.Key, g => g.First());
            try
            {
                var rolled = BomCostRollup.Rollup(bom.ItemId, itemsById, bomsByItem);
                var item = itemsById[bom.ItemId];
                return Results.Ok(new
                {
                    bom.Id, bom.ItemId, item.Sku, bom.Revision,
                    StandardCost = item.UnitCost, RolledCost = Math.Round(rolled, 2),
                    Variance = Math.Round(rolled - item.UnitCost, 2),
                    Lines = bom.Lines.Select(l => new
                    {
                        l.ItemId,
                        Sku = itemsById.TryGetValue(l.ItemId, out var child) ? child.Sku : "",
                        l.Quantity, l.ScrapPercent,
                        ChildRolledCost = Math.Round(BomCostRollup.Rollup(l.ItemId, itemsById, bomsByItem), 2),
                    }).ToList(),
                });
            }
            catch (InvalidOperationException ex)
            {
                return Problems.Conflict(ex.Message);
            }
        }).WithTags("BOM");

        api.MapPost("/boms/{id}/revisions", (string id, BomRevisionRequest req, IErpStore store, HttpContext ctx) =>
        {
            var bom = store.Boms.FirstOrDefault(b => b.Id == id);
            if (bom is null) return Problems.NotFound("Bom", id);
            var validation = new Validator().Required(req.Revision, "revision");
            if (validation.ToProblem() is { } problem) return problem;
            var revision = new Bom
            {
                Id = store.NextNumber("BOM"), ItemId = bom.ItemId,
                Revision = req.Revision, Status = "Active",
                Lines = req.Lines ?? new List<BomLine>(bom.Lines),
            };
            lock (store.Sync)
            {
                bom.Status = "Superseded";
                store.Boms.Add(revision);
            }
            EndpointHelpers.Audit(store, ctx, "revise", "Bom", revision.Id, req.Revision);
            return Results.Created($"/api/v1/boms/{revision.Id}", revision);
        }).WithTags("BOM");
    }

    public static void MapMrp(this RouteGroupBuilder api)
    {
        api.MapGet("/mrp/demand", (IErpStore store) =>
        {
            var demand = store.SalesOrders
                .Where(so => so.Status is "Open" or "Allocated" or "PartiallyShipped")
                .SelectMany(so => so.Lines.Select(l => new
                {
                    so.Number, so.DueDate, l.ItemId,
                    Sku = store.Items.FirstOrDefault(i => i.Id == l.ItemId)?.Sku ?? "",
                    DemandQuantity = l.Quantity - l.ShippedQuantity,
                })).ToList();
            var workOrderDemand = store.WorkOrders
                .Where(wo => wo.Status is "Planned" or "Released" or "InProgress")
                .Select(wo => new
                {
                    Number = wo.Number, DueDate = wo.DueDate, ItemId = wo.ItemId,
                    Sku = store.Items.FirstOrDefault(i => i.Id == wo.ItemId)?.Sku ?? "",
                    DemandQuantity = wo.Quantity - wo.CompletedQuantity,
                });
            return Results.Ok(demand.Concat(workOrderDemand).OrderBy(d => d.DueDate).ToList());
        }).WithTags("MRP");

        api.MapGet("/mrp/shortages", (IErpStore store) => Results.Ok(ComputeShortages(store))).WithTags("MRP");

        api.MapGet("/mrp/planned-orders", (IErpStore store) =>
            Results.Ok(ComputeShortages(store).Select(s => new
            {
                s.ItemId, s.Sku, PlannedQuantity = s.SuggestedQuantity,
                OrderType = s.ItemType == "Raw" ? "Purchase" : "Production",
                ReleaseDate = MrpCalculator.ReleaseDate(DateTime.UtcNow.AddDays(21), s.LeadTimeDays)
                    .ToString("yyyy-MM-dd"),
                s.LeadTimeDays, s.SupplierId,
            }).ToList())).WithTags("MRP");

        api.MapPost("/mrp/run", (MrpRunRequest req, IErpStore store, HttpContext ctx) =>
        {
            var shortages = ComputeShortages(store);
            EndpointHelpers.Audit(store, ctx, "run", "Mrp", req.Plant ?? "all",
                $"{shortages.Count} shortages over {req.HorizonDays} days");
            return Results.Ok(new
            {
                RunAt = DateTime.UtcNow,
                Plant = req.Plant ?? "All plants",
                HorizonDays = req.HorizonDays <= 0 ? 90 : req.HorizonDays,
                ShortageCount = shortages.Count,
                PlannedOrderCount = shortages.Count,
                Shortages = shortages,
                Demo = true,
            });
        }).WithTags("MRP");
    }

    /// <summary>Shortage = open demand + safety stock beyond available + scheduled receipts.</summary>
    private static List<ShortageRow> ComputeShortages(IErpStore store)
    {
        var rows = new List<ShortageRow>();
        foreach (var item in store.Items.Where(i => i.Status == "Active"))
        {
            var salesDemand = store.SalesOrders
                .Where(so => so.Status is "Open" or "Allocated" or "PartiallyShipped")
                .SelectMany(so => so.Lines)
                .Where(l => l.ItemId == item.Id)
                .Sum(l => l.Quantity - l.ShippedQuantity);
            var componentDemand = store.WorkOrders
                .Where(wo => wo.Status is "Planned" or "Released")
                .Sum(wo =>
                {
                    var bom = store.Boms.FirstOrDefault(b => b.ItemId == wo.ItemId && b.Status == "Active");
                    var line = bom?.Lines.FirstOrDefault(l => l.ItemId == item.Id);
                    return line is null ? 0m
                        : MrpCalculator.ComponentDemand(wo.Quantity - wo.CompletedQuantity, line.Quantity, line.ScrapPercent);
                });
            var scheduledReceipts = store.PurchaseOrders
                .Where(po => po.Status is "Open" or "PartiallyReceived")
                .SelectMany(po => po.Lines)
                .Where(l => l.ItemId == item.Id)
                .Sum(l => l.Quantity - l.ReceivedQuantity);
            var gross = salesDemand + componentDemand;
            var net = MrpCalculator.NetRequirement(gross, item.SafetyStock, item.Available, scheduledReceipts);
            if (net <= 0) continue;
            rows.Add(new ShortageRow(
                item.Id, item.Sku, item.Name, item.Type,
                Math.Round(gross, 2), item.OnHand, item.Allocated, item.Available,
                scheduledReceipts, item.SafetyStock, Math.Round(net, 2),
                MrpCalculator.PlannedOrderQuantity(net, 10m, 10m),
                item.LeadTimeDays, item.SupplierId));
        }
        return rows.OrderByDescending(r => r.NetRequirement).ToList();
    }

    private sealed record ShortageRow(
        string ItemId, string Sku, string Name, string ItemType,
        decimal GrossDemand, decimal OnHand, decimal Allocated, decimal Available,
        decimal ScheduledReceipts, decimal SafetyStock, decimal NetRequirement,
        decimal SuggestedQuantity, int LeadTimeDays, string SupplierId);
}
