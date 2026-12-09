using CatchIt.Core.Pricing;

namespace CatchIt.Tests;

/// <summary>The product page's "is this a good price?" line, and the sale-period bands on its chart.</summary>
public class PriceVerdictTests
{
    [Fact]
    public void NoPriceOrNoAverage_GivesNoVerdict()
    {
        Assert.Null(PriceVerdict.For(null, 100, 80));
        Assert.Null(PriceVerdict.For(90, null, 80));
    }

    [Fact]
    public void ThePriceAtItsLowest_BeatsEveryOtherVerdict()
    {
        // 20% under average would also be a sale; being the lowest ever is the stronger message.
        var v = PriceVerdict.For(80, 100, 80)!;
        Assert.Equal(VerdictKind.Lowest, v.Kind);
        Assert.StartsWith("Nothing in its history was cheaper", v.Detail);

        Assert.Equal(VerdictKind.Lowest, PriceVerdict.For(81.5, 100, 80)!.Kind); // within 2% of the low
    }

    [Theory]
    [InlineData(90, VerdictKind.Sale)]     // exactly 10% under: the On Sale rule
    [InlineData(91, VerdictKind.Typical)]  // 9% under is not a sale
    [InlineData(104, VerdictKind.Typical)]
    [InlineData(105, VerdictKind.High)]    // 5% over
    public void ThePrice_IsJudgedAgainstItsOwnAverage(double price, VerdictKind expected)
    {
        Assert.Equal(expected, PriceVerdict.For(price, 100, 50)!.Kind);
    }

    [Fact]
    public void TheDetail_StatesTheNumbers()
    {
        Assert.Equal("14% under its 90-day average of $100.00.", PriceVerdict.For(86, 100, 50)!.Detail);
        Assert.Equal("Level with its 90-day average of $100.00.", PriceVerdict.For(100, 100, 50)!.Detail);
    }

    [Fact]
    public void SaleBands_AreClippedToTheChartAndNamed()
    {
        // Black Friday runs Nov 21 to Dec 3; the chart starts inside it and ends inside back to school next year.
        var bands = SaleEvents.Bands(new DateOnly(2025, 12, 1), new DateOnly(2026, 8, 10)).ToList();

        Assert.Equal((new DateOnly(2025, 12, 1), new DateOnly(2025, 12, 3), "Black Friday / Cyber Monday"), bands[0]);
        Assert.Equal((new DateOnly(2025, 12, 26), new DateOnly(2025, 12, 31), "post-Christmas clearance"), bands[1]);
        Assert.Equal((new DateOnly(2026, 8, 1), new DateOnly(2026, 8, 10), "back to school"), bands[^1]);
    }
}
