// Purpose: Tests for OEE, SPC, supplier scorecard, and order money math.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
using System.Collections.Generic;
using CzernovaErp.Api.Services;
using Xunit;

namespace CzernovaErp.Api.Tests;

public sealed class OperationsTests
{
    // ----- OEE -----
    [Fact] public void Availability_ExcludesDowntime()
        => Assert.Equal(0.9m, OeeCalculator.Availability(480m, 48m));

    [Fact] public void Availability_ZeroPlannedSafe()
        => Assert.Equal(0m, OeeCalculator.Availability(0m, 10m));

    [Fact] public void Performance_CappedAtOne()
        => Assert.Equal(1m, OeeCalculator.Performance(1m, 1000m, 100m));

    [Fact] public void Quality_GoodOverTotal()
        => Assert.Equal(0.95m, OeeCalculator.Quality(95m, 100m));

    [Fact] public void Oee_IsProductOfThree()
        => Assert.Equal(0.9m * 0.8m * 0.95m, OeeCalculator.Oee(0.9m, 0.8m, 0.95m));

    [Fact] public void OeeFromCounts_PerfectShift()
        => Assert.Equal(1m, OeeCalculator.OeeFromCounts(480m, 0m, 1m, 480m, 480m));

    [Fact] public void OeeFromCounts_ScrapReducesOee()
        => Assert.True(OeeCalculator.OeeFromCounts(480m, 0m, 1m, 480m, 240m) < 0.6m);

    // ----- SPC -----
    private static readonly List<double> Samples = new() { 10, 11, 9, 10, 12, 8, 10, 11, 9, 10 };

    [Fact] public void SpcMean_Basic()
        => Assert.Equal(10d, SpcCalculator.Mean(Samples), 6);

    [Fact] public void SpcStdDev_Positive()
        => Assert.True(SpcCalculator.StandardDeviation(Samples) > 0);

    [Fact] public void SpcStdDev_SingleSampleZero()
        => Assert.Equal(0d, SpcCalculator.StandardDeviation(new List<double> { 5 }));

    [Fact] public void ControlLimits_BracketMean()
    {
        var (upper, lower) = SpcCalculator.ControlLimits(Samples);
        Assert.True(upper > 10d && lower < 10d);
    }

    [Fact] public void IsOutOfControl_ExtremeValue()
        => Assert.True(SpcCalculator.IsOutOfControl(100d, Samples));

    [Fact] public void IsOutOfControl_MeanValueInControl()
        => Assert.False(SpcCalculator.IsOutOfControl(10d, Samples));

    [Fact] public void Cp_Basic()
        => Assert.Equal(2d, SpcCalculator.Cp(16d, 4d, 1d), 6);

    [Fact] public void Cpk_CenteredEqualsCp()
        => Assert.Equal(SpcCalculator.Cp(16d, 4d, 1d), SpcCalculator.Cpk(16d, 4d, 10d, 1d), 6);

    [Fact] public void Cpk_OffCenterLower()
        => Assert.True(SpcCalculator.Cpk(16d, 4d, 13d, 1d) < SpcCalculator.Cp(16d, 4d, 1d));

    [Fact] public void DefectRatePercent_Basic()
        => Assert.Equal(12.5m, SpcCalculator.DefectRatePercent(4, 32));

    // ----- Supplier scorecard -----
    [Fact] public void SupplierScore_Weighted()
        => Assert.Equal(90m, SupplierScorecard.Score(100m, 80m, 80m));

    [Theory]
    [InlineData(95, "Preferred")]
    [InlineData(80, "Approved")]
    [InlineData(65, "Conditional")]
    [InlineData(40, "Probation")]
    public void SupplierGrade_Bands(decimal score, string expected)
        => Assert.Equal(expected, SupplierScorecard.Grade(score));

    // ----- Order math -----
    [Fact] public void LineTotal_Basic()
        => Assert.Equal(250m, OrderMath.LineTotal(10m, 25m));

    [Fact] public void Subtotal_SumsLines()
        => Assert.Equal(350m, OrderMath.Subtotal(new[] { (10m, 25m), (4m, 25m) }));

    [Fact] public void Tax_RoundsToCents()
        => Assert.Equal(6.25m, OrderMath.Tax(100m, 6.25m));

    [Fact] public void GrandTotal_DiscountThenTax()
        // 1000 - 10% = 900; + 10% tax = 990.
        => Assert.Equal(990m, OrderMath.GrandTotal(1000m, 10m, 10m));

    [Fact] public void WithinCreditLimit_ExactLimit()
        => Assert.True(OrderMath.WithinCreditLimit(9000m, 1000m, 10000m));

    [Fact] public void WithinCreditLimit_OverLimitRejected()
        => Assert.False(OrderMath.WithinCreditLimit(9000m, 1001m, 10000m));

    [Fact] public void WithinCreditLimit_ZeroLimitMeansUnlimited()
        => Assert.True(OrderMath.WithinCreditLimit(999999m, 1000m, 0m));
}
