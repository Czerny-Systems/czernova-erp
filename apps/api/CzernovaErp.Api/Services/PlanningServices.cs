// ============================================================================
// Purpose: Pure planning math (MRP, BOM rollup, ABC, ATP, reorder, capacity).
//          No I/O: every function is unit-testable and data-driven.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Domain;

// ===== Core Logic =====
namespace CzernovaErp.Api.Services;

/// <summary>Material requirements planning calculations.</summary>
public static class MrpCalculator
{
    /// <summary>Net requirement = gross + safety stock - on hand - scheduled receipts, floored at zero.</summary>
    public static decimal NetRequirement(decimal grossRequirement, decimal safetyStock, decimal onHand, decimal scheduledReceipts)
    {
        var net = grossRequirement + safetyStock - onHand - scheduledReceipts;
        return net > 0 ? net : 0m;
    }

    /// <summary>Shortage is what demand cannot cover from available stock.</summary>
    public static decimal Shortage(decimal demand, decimal onHand, decimal allocated)
    {
        var available = onHand - allocated;
        var shortage = demand - available;
        return shortage > 0 ? shortage : 0m;
    }

    /// <summary>Lot sizing: respect a minimum order quantity and round up to an order multiple.</summary>
    public static decimal PlannedOrderQuantity(decimal netRequirement, decimal minimumOrderQuantity, decimal orderMultiple)
    {
        if (netRequirement <= 0) return 0m;
        var qty = Math.Max(netRequirement, minimumOrderQuantity);
        if (orderMultiple > 1)
            qty = Math.Ceiling(qty / orderMultiple) * orderMultiple;
        return qty;
    }

    /// <summary>Backward scheduling: release date = need date minus lead time (calendar days).</summary>
    public static DateTime ReleaseDate(DateTime needDate, int leadTimeDays)
        => needDate.AddDays(-Math.Max(0, leadTimeDays));

    /// <summary>Exploded component demand including scrap allowance.</summary>
    public static decimal ComponentDemand(decimal parentQuantity, decimal quantityPer, decimal scrapPercent)
        => parentQuantity * quantityPer * (1m + scrapPercent / 100m);
}

/// <summary>Multi-level BOM cost rollup with cycle protection.</summary>
public static class BomCostRollup
{
    public static decimal Rollup(
        string itemId,
        IReadOnlyDictionary<string, Item> itemsById,
        IReadOnlyDictionary<string, Bom> bomsByItemId)
        => Rollup(itemId, itemsById, bomsByItemId, new HashSet<string>());

    private static decimal Rollup(
        string itemId,
        IReadOnlyDictionary<string, Item> itemsById,
        IReadOnlyDictionary<string, Bom> bomsByItemId,
        HashSet<string> visiting)
    {
        if (!itemsById.TryGetValue(itemId, out var item)) return 0m;
        if (!bomsByItemId.TryGetValue(itemId, out var bom) || bom.Lines.Count == 0)
            return item.UnitCost;
        if (!visiting.Add(itemId))
            throw new InvalidOperationException($"Circular BOM detected at item {itemId}.");
        decimal total = 0m;
        foreach (var line in bom.Lines)
        {
            var childCost = Rollup(line.ItemId, itemsById, bomsByItemId, visiting);
            total += MrpCalculator.ComponentDemand(1m, line.Quantity, line.ScrapPercent) * childCost;
        }
        visiting.Remove(itemId);
        return total;
    }

    /// <summary>True when adding child under parent would create a cycle (child already contains parent).</summary>
    public static bool WouldCreateCycle(
        string parentItemId,
        string childItemId,
        IReadOnlyDictionary<string, Bom> bomsByItemId)
    {
        if (parentItemId == childItemId) return true;
        var stack = new Stack<string>();
        var seen = new HashSet<string>();
        stack.Push(childItemId);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (current == parentItemId) return true;
            if (!seen.Add(current)) continue;
            if (bomsByItemId.TryGetValue(current, out var bom))
                foreach (var line in bom.Lines) stack.Push(line.ItemId);
        }
        return false;
    }
}

/// <summary>ABC classification by cumulative share of annual usage value (70/90 thresholds, configurable).</summary>
public static class AbcClassifier
{
    public static Dictionary<string, string> Classify(
        IEnumerable<(string Sku, decimal AnnualUsageValue)> usage,
        decimal aThresholdPercent = 70m,
        decimal bThresholdPercent = 90m)
    {
        var sorted = usage.OrderByDescending(u => u.AnnualUsageValue).ToList();
        var total = sorted.Sum(u => u.AnnualUsageValue);
        var result = new Dictionary<string, string>();
        if (total <= 0)
        {
            foreach (var entry in sorted) result[entry.Sku] = "C";
            return result;
        }
        decimal cumulative = 0m;
        foreach (var entry in sorted)
        {
            cumulative += entry.AnnualUsageValue;
            var sharePercent = cumulative / total * 100m;
            result[entry.Sku] = sharePercent <= aThresholdPercent ? "A"
                : sharePercent <= bThresholdPercent ? "B" : "C";
        }
        return result;
    }
}

/// <summary>Available-to-promise and reorder-point math.</summary>
public static class InventoryMath
{
    /// <summary>ATP = on hand - allocated + scheduled receipts due on/before the promise date.</summary>
    public static decimal AvailableToPromise(
        decimal onHand,
        decimal allocated,
        IEnumerable<(DateTime DueDate, decimal Quantity)> scheduledReceipts,
        DateTime promiseDate)
    {
        var receipts = scheduledReceipts.Where(r => r.DueDate <= promiseDate).Sum(r => r.Quantity);
        return onHand - allocated + receipts;
    }

    public static bool CanPromise(decimal atp, decimal requestedQuantity)
        => requestedQuantity > 0 && atp >= requestedQuantity;

    /// <summary>Reorder point = average daily usage x lead time + safety stock.</summary>
    public static decimal ReorderPoint(decimal averageDailyUsage, int leadTimeDays, decimal safetyStock)
        => averageDailyUsage * Math.Max(0, leadTimeDays) + safetyStock;

    public static bool NeedsReorder(decimal onHand, decimal allocated, decimal reorderPoint)
        => onHand - allocated <= reorderPoint;

    /// <summary>Apply an adjustment; the backend refuses to drive stock negative.</summary>
    public static decimal Adjust(decimal onHand, decimal delta)
    {
        var result = onHand + delta;
        if (result < 0)
            throw new InvalidOperationException("Adjustment would drive on-hand stock negative.");
        return result;
    }

    /// <summary>Inventory turns = annual cost of goods sold / average inventory value.</summary>
    public static decimal InventoryTurns(decimal annualCogs, decimal averageInventoryValue)
        => averageInventoryValue <= 0 ? 0m : annualCogs / averageInventoryValue;
}

/// <summary>Work-center capacity loading.</summary>
public static class CapacityCalculator
{
    public static decimal LoadPercent(decimal requiredHours, decimal availableHours)
        => availableHours <= 0 ? 0m : requiredHours / availableHours * 100m;

    public static bool IsOverloaded(decimal requiredHours, decimal availableHours)
        => LoadPercent(requiredHours, availableHours) > 100m;

    /// <summary>Required hours for a routing operation across a work-order quantity.</summary>
    public static decimal RequiredHours(decimal setupMinutes, decimal runMinutesPerUnit, decimal quantity, decimal efficiency)
    {
        var effectiveEfficiency = efficiency <= 0 ? 1m : efficiency;
        return (setupMinutes + runMinutesPerUnit * quantity) / 60m / effectiveEfficiency;
    }
}
