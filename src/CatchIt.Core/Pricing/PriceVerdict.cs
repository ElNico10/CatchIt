using System.Globalization;

namespace CatchIt.Core.Pricing;

/// <summary>How the current price compares with the product's own history.</summary>
public enum VerdictKind
{
    /// <summary>At or within 2% of the lowest price ever recorded.</summary>
    Lowest,
    /// <summary>On sale: at least 10% under the 90-day average (the same rule as the On Sale tag).</summary>
    Sale,
    /// <summary>Within the normal range of the 90-day average.</summary>
    Typical,
    /// <summary>At least 5% over the 90-day average.</summary>
    High,
}

/// <summary>A one-line answer to "is this a good price?", shown on the product screens of both apps.</summary>
/// <param name="Kind">Which case applies; the page colours the line by it.</param>
/// <param name="Headline">The short answer, such as "On sale".</param>
/// <param name="Detail">The numbers behind it, such as "14% under its 90-day average of $129.99".</param>
public record PriceVerdict(VerdictKind Kind, string Headline, string Detail)
{
    /// <summary>How close to the lowest recorded price still counts as "at its lowest".</summary>
    public const double NearLowest = 0.02;

    /// <summary>How far over the 90-day average counts as "above its usual price".</summary>
    public const double HighGap = 0.05;

    /// <summary>Works out the verdict, or returns null when there is no price or not enough history to judge.</summary>
    /// <param name="current">Today's price.</param>
    /// <param name="average90">The 90-day average, or null with under 90 days of history.</param>
    /// <param name="lowestEver">The lowest price ever recorded, if known.</param>
    public static PriceVerdict? For(double? current, double? average90, double? lowestEver)
    {
        if (current is not { } price || average90 is not { } avg || avg <= 0)
            return null;

        var gap = (price - avg) / avg;
        var vsAverage = $"{Math.Abs(gap):0%} {(gap < 0 ? "under" : "over")} its 90-day average of {Money(avg)}";

        // The lowest-ever check comes first: it is the strongest reason to buy now, and a sale price usually is one.
        if (lowestEver is { } low && price <= low * (1 + NearLowest))
            return new(VerdictKind.Lowest, "At its lowest recorded price",
                price <= low ? $"Nothing in its history was cheaper. {Cap(vsAverage)}." : $"Within 2% of the lowest ever ({Money(low)}). {Cap(vsAverage)}.");

        if (SaleCheck.IsOnSale(price, avg))
            return new(VerdictKind.Sale, "On sale", Cap(vsAverage) + ".");

        if (gap >= HighGap)
            return new(VerdictKind.High, "Above its usual price", Cap(vsAverage) + ". It has been cheaper recently.");

        return new(VerdictKind.Typical, "A typical price",
            Math.Abs(gap) < 0.005 ? $"Level with its 90-day average of {Money(avg)}." : Cap(vsAverage) + ".");
    }

    private static string Money(double price) => "$" + price.ToString("N2", CultureInfo.InvariantCulture);

    private static string Cap(string s) => char.ToUpperInvariant(s[0]) + s[1..];
}
