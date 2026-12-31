// ============================================================================
// Purpose: Pure operations math (OEE, SPC, supplier scorecard, order totals).
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;

// ===== Core Logic =====
namespace CzernovaErp.Api.Services;

/// <summary>Overall Equipment Effectiveness = Availability x Performance x Quality.</summary>
public static class OeeCalculator
{
    public static decimal Availability(decimal plannedMinutes, decimal downtimeMinutes)
        => plannedMinutes <= 0 ? 0m : Math.Max(0m, (plannedMinutes - downtimeMinutes) / plannedMinutes);

    public static decimal Performance(decimal idealCycleMinutes, decimal totalUnits, decimal operatingMinutes)
        => operatingMinutes <= 0 ? 0m : Math.Min(1m, idealCycleMinutes * totalUnits / operatingMinutes);

    public static decimal Quality(decimal goodUnits, decimal totalUnits)
        => totalUnits <= 0 ? 0m : goodUnits / totalUnits;

    public static decimal Oee(decimal availability, decimal performance, decimal quality)
        => availability * performance * quality;

    public static decimal OeeFromCounts(
        decimal plannedMinutes, decimal downtimeMinutes,
        decimal idealCycleMinutes, decimal totalUnits, decimal goodUnits)
    {
        var operating = Math.Max(0m, plannedMinutes - downtimeMinutes);
        return Oee(
            Availability(plannedMinutes, downtimeMinutes),
            Performance(idealCycleMinutes, totalUnits, operating),
            Quality(goodUnits, totalUnits));
    }
}

/// <summary>Statistical process control: control limits and process capability.</summary>
public static class SpcCalculator
{
    public static double Mean(IReadOnlyList<double> samples)
        => samples.Count == 0 ? 0d : samples.Average();

    /// <summary>Sample standard deviation (n-1 denominator).</summary>
    public static double StandardDeviation(IReadOnlyList<double> samples)
    {
        if (samples.Count < 2) return 0d;
        var mean = Mean(samples);
        var sumSquares = samples.Sum(s => (s - mean) * (s - mean));
        return Math.Sqrt(sumSquares / (samples.Count - 1));
    }

    public static (double Upper, double Lower) ControlLimits(IReadOnlyList<double> samples, double sigmaMultiplier = 3d)
    {
        var mean = Mean(samples);
        var sigma = StandardDeviation(samples);
        return (mean + sigmaMultiplier * sigma, mean - sigmaMultiplier * sigma);
    }

    public static bool IsOutOfControl(double value, IReadOnlyList<double> samples)
    {
        var (upper, lower) = ControlLimits(samples);
        return value > upper || value < lower;
    }

    /// <summary>Cp = (USL - LSL) / 6 sigma.</summary>
    public static double Cp(double upperSpecLimit, double lowerSpecLimit, double sigma)
        => sigma <= 0 ? 0d : (upperSpecLimit - lowerSpecLimit) / (6d * sigma);

    /// <summary>Cpk = min(USL - mean, mean - LSL) / 3 sigma.</summary>
    public static double Cpk(double upperSpecLimit, double lowerSpecLimit, double mean, double sigma)
        => sigma <= 0 ? 0d : Math.Min(upperSpecLimit - mean, mean - lowerSpecLimit) / (3d * sigma);

    public static decimal DefectRatePercent(int defects, int sampleSize)
        => sampleSize <= 0 ? 0m : (decimal)defects / sampleSize * 100m;
}

/// <summary>Weighted supplier scorecard (quality, delivery, price responsiveness).</summary>
public static class SupplierScorecard
{
    public static decimal Score(decimal qualityPercent, decimal onTimePercent, decimal priceScorePercent)
        => Math.Round(qualityPercent * 0.5m + onTimePercent * 0.35m + priceScorePercent * 0.15m, 2);

    public static string Grade(decimal score)
        => score >= 90m ? "Preferred" : score >= 75m ? "Approved" : score >= 60m ? "Conditional" : "Probation";
}

/// <summary>Order money math: line totals, tax, discount. Backend is the authority.</summary>
public static class OrderMath
{
    public static decimal LineTotal(decimal quantity, decimal unitPrice) => quantity * unitPrice;

    public static decimal Subtotal(IEnumerable<(decimal Quantity, decimal UnitPrice)> lines)
        => lines.Sum(l => LineTotal(l.Quantity, l.UnitPrice));

    public static decimal Tax(decimal taxableAmount, decimal taxRatePercent)
        => Math.Round(taxableAmount * taxRatePercent / 100m, 2);

    public static decimal Discount(decimal subtotal, decimal discountPercent)
        => Math.Round(subtotal * discountPercent / 100m, 2);

    public static decimal GrandTotal(decimal subtotal, decimal discountPercent, decimal taxRatePercent)
    {
        var afterDiscount = subtotal - Discount(subtotal, discountPercent);
        return afterDiscount + Tax(afterDiscount, taxRatePercent);
    }

    /// <summary>Credit check: an order may not push a customer past their credit limit.</summary>
    public static bool WithinCreditLimit(decimal currentBalance, decimal orderTotal, decimal creditLimit)
        => creditLimit <= 0 || currentBalance + orderTotal <= creditLimit;
}
