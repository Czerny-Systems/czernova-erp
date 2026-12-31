// Purpose: Tests for GL balance, variance, approvals, RBAC, idempotency.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Domain;
using CzernovaErp.Api.Services;
using Xunit;

namespace CzernovaErp.Api.Tests;

public sealed class FinanceTests
{
    private static List<JournalLine> Balanced() => new()
    {
        new JournalLine { AccountCode = "1200", Debit = 500m },
        new JournalLine { AccountCode = "2000", Credit = 500m },
    };

    [Fact] public void Gl_BalancedEntry()
        => Assert.True(GlService.IsBalanced(Balanced()));

    [Fact] public void Gl_UnbalancedRejected()
    {
        var lines = Balanced();
        lines[1].Credit = 499m;
        Assert.False(GlService.IsBalanced(lines));
    }

    [Fact] public void Gl_SingleLineRejected()
        => Assert.False(GlService.IsBalanced(new List<JournalLine>
            { new() { AccountCode = "1200", Debit = 1m } }));

    [Fact] public void Gl_ZeroEntryRejected()
        => Assert.False(GlService.IsBalanced(new List<JournalLine>
        {
            new() { AccountCode = "1200" }, new() { AccountCode = "2000" },
        }));

    [Fact] public void Gl_NegativeAmountsDetected()
        => Assert.True(GlService.HasNegativeAmounts(new List<JournalLine>
            { new() { AccountCode = "1200", Debit = -5m } }));

    [Fact] public void Gl_LineBothSidesDetected()
        => Assert.True(GlService.LineHasBothSides(
            new JournalLine { AccountCode = "1200", Debit = 5m, Credit = 5m }));

    [Fact] public void TrialBalance_TiesWhenEqual()
    {
        var accounts = new[]
        {
            new GlAccount { Code = "1000", NormalBalance = "Debit", Balance = 700m },
            new GlAccount { Code = "2000", NormalBalance = "Credit", Balance = 700m },
        };
        Assert.True(GlService.TrialBalanceTies(accounts));
    }

    [Fact] public void TrialBalance_DetectsMismatch()
    {
        var accounts = new[]
        {
            new GlAccount { Code = "1000", NormalBalance = "Debit", Balance = 701m },
            new GlAccount { Code = "2000", NormalBalance = "Credit", Balance = 700m },
        };
        Assert.False(GlService.TrialBalanceTies(accounts));
    }

    [Fact] public void DaysSalesOutstanding_Basic()
        => Assert.Equal(36.5m, GlService.DaysSalesOutstanding(100000m, 1000000m, 365));

    // ----- Variance -----
    [Fact] public void PriceVariance_UnfavorablePositive()
        => Assert.Equal(200m, VarianceCalculator.PriceVariance(12m, 10m, 100m));

    [Fact] public void UsageVariance_Basic()
        => Assert.Equal(50m, VarianceCalculator.UsageVariance(105m, 100m, 10m));

    [Fact] public void VariancePercent_Basic()
        => Assert.Equal(10m, VarianceCalculator.VariancePercent(110m, 100m));

    [Theory]
    [InlineData(5, "Unfavorable")]
    [InlineData(-5, "Favorable")]
    [InlineData(0, "OnStandard")]
    public void Favorability_Bands(decimal variance, string expected)
        => Assert.Equal(expected, VarianceCalculator.Favorability(variance));

    // ----- Approvals -----
    [Theory]
    [InlineData(5000, "Manager")]
    [InlineData(25000, "Director")]
    [InlineData(250000, "Executive")]
    public void RequiredRole_ByAmount(decimal amount, string expected)
        => Assert.Equal(expected, ApprovalFlow.RequiredRoleFor(amount));

    [Fact] public void CanDecide_ManagerApprovesManagerLevel()
        => Assert.True(ApprovalFlow.CanDecide("Pending", "Manager", "Manager"));

    [Fact] public void CanDecide_OperatorCannotApprove()
        => Assert.False(ApprovalFlow.CanDecide("Pending", "Operator", "Manager"));

    [Fact] public void CanDecide_AlreadyDecidedLocked()
        => Assert.False(ApprovalFlow.CanDecide("Approved", "Admin", "Manager"));

    [Fact] public void NextStatus_Approve()
        => Assert.Equal("Approved", ApprovalFlow.NextStatus("Approve"));

    [Fact] public void NextStatus_RejectCaseInsensitive()
        => Assert.Equal("Rejected", ApprovalFlow.NextStatus("reject"));

    [Fact] public void NextStatus_InvalidThrows()
        => Assert.Throws<ArgumentException>(() => ApprovalFlow.NextStatus("Maybe"));

    // ----- RBAC -----
    [Fact] public void Rbac_ExactPermission()
        => Assert.True(RbacService.HasPermission(new[] { "inventory.read" }, "inventory.read"));

    [Fact] public void Rbac_ModuleWildcard()
        => Assert.True(RbacService.HasPermission(new[] { "inventory.*" }, "inventory.write"));

    [Fact] public void Rbac_GlobalWildcard()
        => Assert.True(RbacService.HasPermission(new[] { "*" }, "finance.post"));

    [Fact] public void Rbac_DeniesUnrelatedModule()
        => Assert.False(RbacService.HasPermission(new[] { "inventory.*" }, "finance.post"));

    [Fact] public void Rbac_HasAny()
        => Assert.True(RbacService.HasAnyPermission(new[] { "quality.*" }, "finance.post", "quality.write"));

    // ----- Idempotency -----
    [Fact] public void Fingerprint_StableForSamePayload()
        => Assert.Equal(
            IdempotencyService.Fingerprint("sales-orders", "{\"a\":1}"),
            IdempotencyService.Fingerprint("sales-orders", "{\"a\":1}"));

    [Fact] public void Fingerprint_DiffersByScope()
        => Assert.NotEqual(
            IdempotencyService.Fingerprint("sales-orders", "x"),
            IdempotencyService.Fingerprint("purchase-orders", "x"));

    [Theory]
    [InlineData("abc-123", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidKey_Cases(string? key, bool expected)
        => Assert.Equal(expected, IdempotencyService.IsValidKey(key));
}
