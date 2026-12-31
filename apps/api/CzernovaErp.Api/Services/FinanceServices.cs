// ============================================================================
// Purpose: Pure finance / workflow logic (GL balance, variance, approvals,
//          RBAC permission checks, idempotency fingerprints).
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using CzernovaErp.Api.Domain;

// ===== Core Logic =====
namespace CzernovaErp.Api.Services;

/// <summary>General-ledger integrity rules.</summary>
public static class GlService
{
    public static bool IsBalanced(IEnumerable<JournalLine> lines)
    {
        var materialized = lines.ToList();
        if (materialized.Count < 2) return false;
        var debit = materialized.Sum(l => l.Debit);
        var credit = materialized.Sum(l => l.Credit);
        return debit > 0 && debit == credit;
    }

    public static bool HasNegativeAmounts(IEnumerable<JournalLine> lines)
        => lines.Any(l => l.Debit < 0 || l.Credit < 0);

    public static bool LineHasBothSides(JournalLine line) => line.Debit > 0 && line.Credit > 0;

    /// <summary>Trial balance check: total debits across accounts equal total credits.</summary>
    public static bool TrialBalanceTies(IEnumerable<GlAccount> accounts)
    {
        var debitTotal = accounts.Where(a => a.NormalBalance == "Debit").Sum(a => a.Balance);
        var creditTotal = accounts.Where(a => a.NormalBalance == "Credit").Sum(a => a.Balance);
        return debitTotal == creditTotal;
    }

    /// <summary>Days sales outstanding = receivables / revenue x days in period.</summary>
    public static decimal DaysSalesOutstanding(decimal receivables, decimal revenue, int daysInPeriod)
        => revenue <= 0 ? 0m : receivables / revenue * daysInPeriod;
}

/// <summary>Standard-cost variance analysis.</summary>
public static class VarianceCalculator
{
    /// <summary>Price variance = (actual price - standard price) x actual quantity. Positive = unfavorable.</summary>
    public static decimal PriceVariance(decimal actualPrice, decimal standardPrice, decimal actualQuantity)
        => (actualPrice - standardPrice) * actualQuantity;

    /// <summary>Usage variance = (actual quantity - standard quantity) x standard price.</summary>
    public static decimal UsageVariance(decimal actualQuantity, decimal standardQuantity, decimal standardPrice)
        => (actualQuantity - standardQuantity) * standardPrice;

    public static decimal VariancePercent(decimal actual, decimal standard)
        => standard == 0 ? 0m : (actual - standard) / standard * 100m;

    public static string Favorability(decimal variance)
        => variance > 0 ? "Unfavorable" : variance < 0 ? "Favorable" : "OnStandard";
}

/// <summary>Approval workflow rules: amount thresholds pick the required role.</summary>
public static class ApprovalFlow
{
    public const decimal ManagerLimit = 10000m;
    public const decimal DirectorLimit = 50000m;

    public static string RequiredRoleFor(decimal amount)
        => amount <= ManagerLimit ? "Manager" : amount <= DirectorLimit ? "Director" : "Executive";

    public static bool CanDecide(string currentStatus, string deciderRole, string requiredRole)
    {
        if (currentStatus != "Pending") return false;
        return RoleRank(deciderRole) >= RoleRank(requiredRole);
    }

    public static int RoleRank(string role) => role switch
    {
        "Operator" => 1,
        "Supervisor" => 2,
        "Manager" => 3,
        "Director" => 4,
        "Executive" => 5,
        "Admin" => 6,
        _ => 0,
    };

    public static string NextStatus(string decision)
        => decision.Equals("Approve", StringComparison.OrdinalIgnoreCase) ? "Approved"
         : decision.Equals("Reject", StringComparison.OrdinalIgnoreCase) ? "Rejected"
         : throw new ArgumentException("Decision must be Approve or Reject.", nameof(decision));
}

/// <summary>Role-based access control permission checks (supports "module.*" and "*" wildcards).</summary>
public static class RbacService
{
    public static bool HasPermission(IEnumerable<string> grantedPermissions, string requiredPermission)
    {
        foreach (var granted in grantedPermissions)
        {
            if (granted == "*" || granted == requiredPermission) return true;
            if (granted.EndsWith(".*", StringComparison.Ordinal))
            {
                var module = granted[..^2];
                if (requiredPermission.StartsWith(module + ".", StringComparison.Ordinal)) return true;
            }
        }
        return false;
    }

    public static bool HasAnyPermission(IEnumerable<string> grantedPermissions, params string[] required)
        => required.Any(r => HasPermission(grantedPermissions, r));
}

/// <summary>Idempotency helpers: a stable fingerprint detects key reuse with a different payload.</summary>
public static class IdempotencyService
{
    public static string Fingerprint(string scope, string payload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(scope + "|" + payload));
        return Convert.ToHexString(bytes);
    }

    public static bool IsValidKey(string? key)
        => !string.IsNullOrWhiteSpace(key) && key.Length <= 200;
}
