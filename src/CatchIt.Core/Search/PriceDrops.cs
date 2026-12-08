namespace CatchIt.Core.Search;

/// <summary>A listing on the home page, with the 90-day average it is compared against.</summary>
/// <param name="Hit">The listing.</param>
/// <param name="Average90">Its 90-day average price, or null with too little history.</param>
public record Deal(ListingHit Hit, double? Average90)
{
    /// <summary>How far under the average the price is, as a fraction (0.14 = 14% under), or null.</summary>
    public double? UnderAverage => Hit.CurrentPrice is { } p && Average90 is { } a && a > 0 ? (a - p) / a : null;
}

/// <summary>The home page listings and whether they are sales.</summary>
/// <param name="Deals">The listings, biggest drop first for sales, otherwise cheapest first.</param>
/// <param name="AreSales">True when these are sale prices; false when nothing is on sale and the cheapest listings are shown instead.</param>
public record PriceDropList(IReadOnlyList<Deal> Deals, bool AreSales);

/// <summary>Picks the listings both home pages (desktop and web) open on, so the first screen already has real content.</summary>
public static class PriceDrops
{
    /// <summary>The listings looked at: the cheapest this many in the catalog.</summary>
    public const int Pool = 300;

    /// <summary>
    /// The listings on sale among the cheapest in the catalog, one per product, biggest drop first.
    /// When none is on sale, the cheapest listings instead.
    /// </summary>
    /// <param name="search">Finds the cheapest listings.</param>
    /// <param name="details">Supplies each pick's 90-day average.</param>
    /// <param name="count">How many to return.</param>
    public static PriceDropList Load(ListingSearchService search, ProductDetailService details, int count)
    {
        // One listing per product, so a sale that runs at two marketplaces does not fill the list twice.
        // shortcut: only the cheapest Pool listings are looked at, so on a huge catalog a pricier sale can be missed; fine for a front page.
        var browse = search.Search(null, ListingFilters.None, Pool).Hits.DistinctBy(h => h.ProductId).ToList();
        var picks = browse.Where(h => h.OnSale).Take(count).ToList();
        var areSales = picks.Count > 0;
        if (!areSales)
            picks = browse.Take(count).ToList();
        var deals = picks.Select(h => new Deal(h, details.GetDetail(h.ListingId)?.Average90));
        // Biggest drop first for sales; otherwise keep the cheapest-first order.
        return new PriceDropList((areSales ? deals.OrderByDescending(d => d.UnderAverage ?? 0) : deals).ToList(), areSales);
    }
}
