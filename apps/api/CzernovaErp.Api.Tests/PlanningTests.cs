// Purpose: Tests for MRP, BOM rollup, ABC, ATP, inventory, and capacity math.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Domain;
using CzernovaErp.Api.Services;
using Xunit;

namespace CzernovaErp.Api.Tests;

public sealed class PlanningTests
{
    // ----- MRP -----
    [Fact] public void NetRequirement_SubtractsStockAndReceipts()
        => Assert.Equal(70m, MrpCalculator.NetRequirement(100m, 20m, 30m, 20m));

    [Fact] public void NetRequirement_FloorsAtZero()
        => Assert.Equal(0m, MrpCalculator.NetRequirement(10m, 5m, 100m, 50m));

    [Fact] public void Shortage_CountsAllocation()
        => Assert.Equal(40m, MrpCalculator.Shortage(100m, 80m, 20m));

    [Fact] public void Shortage_ZeroWhenCovered()
        => Assert.Equal(0m, MrpCalculator.Shortage(50m, 80m, 20m));

    [Fact] public void PlannedOrder_RoundsUpToMultiple()
        => Assert.Equal(120m, MrpCalculator.PlannedOrderQuantity(101m, 10m, 20m));

    [Fact] public void PlannedOrder_RespectsMinimum()
        => Assert.Equal(50m, MrpCalculator.PlannedOrderQuantity(5m, 50m, 1m));

    [Fact] public void PlannedOrder_ZeroWhenNoNeed()
        => Assert.Equal(0m, MrpCalculator.PlannedOrderQuantity(0m, 50m, 10m));

    [Fact] public void ReleaseDate_SubtractsLeadTime()
        => Assert.Equal(new DateTime(2026, 2, 1), MrpCalculator.ReleaseDate(new DateTime(2026, 2, 15), 14));

    [Fact] public void ComponentDemand_IncludesScrap()
        => Assert.Equal(105m, MrpCalculator.ComponentDemand(50m, 2m, 5m));

    // ----- BOM rollup -----
    private static (Dictionary<string, Item>, Dictionary<string, Bom>) SampleBom()
    {
        var items = new Dictionary<string, Item>
        {
            ["FG"] = new Item { Id = "FG", UnitCost = 999m },
            ["SUB"] = new Item { Id = "SUB", UnitCost = 999m },
            ["RAW1"] = new Item { Id = "RAW1", UnitCost = 10m },
            ["RAW2"] = new Item { Id = "RAW2", UnitCost = 5m },
        };
        var boms = new Dictionary<string, Bom>
        {
            ["FG"] = new Bom { ItemId = "FG", Lines = new List<BomLine>
            {
                new() { ItemId = "SUB", Quantity = 2m, ScrapPercent = 0m },
                new() { ItemId = "RAW2", Quantity = 4m, ScrapPercent = 0m },
            } },
            ["SUB"] = new Bom { ItemId = "SUB", Lines = new List<BomLine>
            {
                new() { ItemId = "RAW1", Quantity = 3m, ScrapPercent = 0m },
            } },
        };
        return (items, boms);
    }

    [Fact] public void BomRollup_MultiLevel()
    {
        var (items, boms) = SampleBom();
        // SUB = 3*10 = 30; FG = 2*30 + 4*5 = 80.
        Assert.Equal(80m, BomCostRollup.Rollup("FG", items, boms));
    }

    [Fact] public void BomRollup_LeafUsesUnitCost()
    {
        var (items, boms) = SampleBom();
        Assert.Equal(10m, BomCostRollup.Rollup("RAW1", items, boms));
    }

    [Fact] public void BomRollup_UnknownItemIsZero()
    {
        var (items, boms) = SampleBom();
        Assert.Equal(0m, BomCostRollup.Rollup("NOPE", items, boms));
    }

    [Fact] public void BomRollup_CycleThrows()
    {
        var items = new Dictionary<string, Item>
        {
            ["A"] = new Item { Id = "A" }, ["B"] = new Item { Id = "B" },
        };
        var boms = new Dictionary<string, Bom>
        {
            ["A"] = new Bom { ItemId = "A", Lines = new List<BomLine> { new() { ItemId = "B", Quantity = 1m } } },
            ["B"] = new Bom { ItemId = "B", Lines = new List<BomLine> { new() { ItemId = "A", Quantity = 1m } } },
        };
        Assert.Throws<InvalidOperationException>(() => BomCostRollup.Rollup("A", items, boms));
    }

    [Fact] public void WouldCreateCycle_DetectsAncestor()
    {
        var (_, boms) = SampleBom();
        Assert.True(BomCostRollup.WouldCreateCycle("SUB", "FG", boms));
    }

    [Fact] public void WouldCreateCycle_AllowsLeaf()
    {
        var (_, boms) = SampleBom();
        Assert.False(BomCostRollup.WouldCreateCycle("FG", "RAW1", boms));
    }

    [Fact] public void WouldCreateCycle_SelfReference()
    {
        var (_, boms) = SampleBom();
        Assert.True(BomCostRollup.WouldCreateCycle("FG", "FG", boms));
    }

    // ----- ABC -----
    [Fact] public void Abc_TopItemIsA()
    {
        var result = AbcClassifier.Classify(new[] { ("A1", 700m), ("B1", 200m), ("C1", 100m) });
        Assert.Equal("A", result["A1"]);
    }

    [Fact] public void Abc_MiddleItemIsB()
    {
        var result = AbcClassifier.Classify(new[] { ("A1", 700m), ("B1", 200m), ("C1", 100m) });
        Assert.Equal("B", result["B1"]);
    }

    [Fact] public void Abc_TailItemIsC()
    {
        var result = AbcClassifier.Classify(new[] { ("A1", 700m), ("B1", 200m), ("C1", 100m) });
        Assert.Equal("C", result["C1"]);
    }

    [Fact] public void Abc_ZeroUsageAllC()
    {
        var result = AbcClassifier.Classify(new[] { ("X", 0m), ("Y", 0m) });
        Assert.All(result.Values, v => Assert.Equal("C", v));
    }

    // ----- ATP / inventory -----
    [Fact] public void Atp_IncludesReceiptsBeforePromiseDate()
    {
        var receipts = new[]
        {
            (new DateTime(2026, 2, 1), 50m),
            (new DateTime(2026, 3, 1), 500m),
        };
        Assert.Equal(130m, InventoryMath.AvailableToPromise(100m, 20m, receipts, new DateTime(2026, 2, 15)));
    }

    [Fact] public void CanPromise_ExactQuantity()
        => Assert.True(InventoryMath.CanPromise(50m, 50m));

    [Fact] public void CanPromise_RejectsOverPromise()
        => Assert.False(InventoryMath.CanPromise(50m, 51m));

    [Fact] public void ReorderPoint_LeadTimeDemandPlusSafety()
        => Assert.Equal(170m, InventoryMath.ReorderPoint(10m, 12, 50m));

    [Fact] public void NeedsReorder_AtPoint()
        => Assert.True(InventoryMath.NeedsReorder(120m, 20m, 100m));

    [Fact] public void Adjust_AppliesDelta()
        => Assert.Equal(85m, InventoryMath.Adjust(100m, -15m));

    [Fact] public void Adjust_RefusesNegativeStock()
        => Assert.Throws<InvalidOperationException>(() => InventoryMath.Adjust(10m, -11m));

    [Fact] public void InventoryTurns_Basic()
        => Assert.Equal(4m, InventoryMath.InventoryTurns(400000m, 100000m));

    [Fact] public void InventoryTurns_ZeroInventorySafe()
        => Assert.Equal(0m, InventoryMath.InventoryTurns(400000m, 0m));

    // ----- Capacity -----
    [Fact] public void LoadPercent_Basic()
        => Assert.Equal(75m, CapacityCalculator.LoadPercent(60m, 80m));

    [Fact] public void IsOverloaded_OverHundred()
        => Assert.True(CapacityCalculator.IsOverloaded(90m, 80m));

    [Fact] public void IsOverloaded_ExactlyFullIsNotOverloaded()
        => Assert.False(CapacityCalculator.IsOverloaded(80m, 80m));

    [Fact] public void RequiredHours_IncludesSetupAndEfficiency()
        // (60 + 6*10) minutes = 2h at 100% efficiency; at 50% efficiency = 4h.
        => Assert.Equal(4m, CapacityCalculator.RequiredHours(60m, 6m, 10m, 0.5m));
}
