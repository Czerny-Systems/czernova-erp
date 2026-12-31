// Purpose: Seed-data integrity tests: contract counts, trial balance,
//          multi-level BOM rollup on real seed, audit + numbering behavior.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
using System.Linq;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Services;
using Xunit;

namespace CzernovaErp.Api.Tests;

public sealed class SeedTests
{
    private readonly InMemoryErpStore _store = new();

    [Fact] public void Seed_ItemCount() => Assert.Equal(40, _store.Items.Count);
    [Fact] public void Seed_SupplierCount() => Assert.Equal(12, _store.Suppliers.Count);
    [Fact] public void Seed_CustomerCount() => Assert.Equal(14, _store.Customers.Count);
    [Fact] public void Seed_EmployeeCount() => Assert.Equal(24, _store.Employees.Count);
    [Fact] public void Seed_WorkCenterCount() => Assert.Equal(10, _store.WorkCenters.Count);
    [Fact] public void Seed_WorkOrderCount() => Assert.Equal(18, _store.WorkOrders.Count);
    [Fact] public void Seed_PurchaseOrderCount() => Assert.Equal(16, _store.PurchaseOrders.Count);
    [Fact] public void Seed_SalesOrderCount() => Assert.Equal(15, _store.SalesOrders.Count);
    [Fact] public void Seed_GlAccountCount() => Assert.Equal(30, _store.Accounts.Count);
    [Fact] public void Seed_AssetCount() => Assert.Equal(14, _store.Assets.Count);
    [Fact] public void Seed_SixFinishedGoods()
        => Assert.Equal(6, _store.Items.Count(i => i.Type == "Finished"));
    [Fact] public void Seed_TwoPlants() => Assert.Equal(2, _store.Plants.Count);

    [Fact] public void Seed_TrialBalanceTies()
        => Assert.True(GlService.TrialBalanceTies(_store.Accounts));

    [Fact] public void Seed_AllJournalEntriesBalanced()
        => Assert.All(_store.Journal, entry => Assert.True(entry.IsBalanced));

    [Fact] public void Seed_EveryFinishedGoodHasBom()
    {
        foreach (var item in _store.Items.Where(i => i.Type == "Finished"))
            Assert.Contains(_store.Boms, b => b.ItemId == item.Id);
    }

    [Fact] public void Seed_BomRollupPositiveForFinishedGoods()
    {
        var itemsById = _store.Items.ToDictionary(i => i.Id);
        var bomsByItem = _store.Boms.GroupBy(b => b.ItemId).ToDictionary(g => g.Key, g => g.First());
        foreach (var item in _store.Items.Where(i => i.Type == "Finished"))
            Assert.True(BomCostRollup.Rollup(item.Id, itemsById, bomsByItem) > 0);
    }

    [Fact] public void Seed_NoNegativeStock()
        => Assert.All(_store.Items, i => Assert.True(i.OnHand >= 0));

    [Fact] public void Seed_SkusUnique()
        => Assert.Equal(_store.Items.Count, _store.Items.Select(i => i.Sku).Distinct().Count());

    [Fact] public void Store_AuditAppend()
    {
        var before = _store.AuditLog.Count;
        _store.AddAudit("tester", "create", "Item", "ITM-001");
        Assert.Equal(before + 1, _store.AuditLog.Count);
        Assert.Equal("tester", _store.AuditLog[^1].Actor);
    }

    [Fact] public void Store_NextNumberIncrements()
    {
        var first = _store.NextNumber("WO");
        var second = _store.NextNumber("WO");
        Assert.NotEqual(first, second);
    }

    [Fact] public void Seed_DeterministicAcrossStores()
    {
        var other = new InMemoryErpStore();
        Assert.Equal(
            _store.Items.Select(i => i.Sku).ToList(),
            other.Items.Select(i => i.Sku).ToList());
        Assert.Equal(
            _store.Accounts.Sum(a => a.Balance),
            other.Accounts.Sum(a => a.Balance));
    }
}
