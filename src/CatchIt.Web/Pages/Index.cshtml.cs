using CatchIt.Core.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatchIt.Web.Pages;

/// <summary>A listing on the home page, with the 90-day average it is compared against.</summary>
/// <param name="Hit">The listing.</param>
/// <param name="Average90">Its 90-day average price, or null with too little history.</param>
public record Deal(ListingHit Hit, double? Average90)
{
    /// <summary>How far under the average the price is, as a fraction (0.14 = 14% under), or null.</summary>
    public double? UnderAverage => Hit.CurrentPrice is { } p && Average90 is { } a && a > 0 ? (a - p) / a : null;
}

/// <summary>
/// The search page (user stories #5 to #11). With text or a filter it shows matching listings, cheapest first;
/// with neither, it shows the current price drops, so the first page a visitor sees already has real content.
/// </summary>
public class IndexModel(ListingSearchService search, ProductDetailService details) : PageModel
{
    /// <summary>How many listings the home page shows.</summary>
    public const int DealCount = 8;

    /// <summary>What was typed into the search box.</summary>
    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    /// <summary>The brand-tier filter (1 to 3), or null for any.</summary>
    [BindProperty(SupportsGet = true)]
    public int? Tier { get; set; }

    /// <summary>The minimum seller rating, or null for any.</summary>
    [BindProperty(SupportsGet = true)]
    public double? MinRating { get; set; }

    /// <summary>The results, or null when nothing was searched.</summary>
    public ListingSearchPage? Result { get; private set; }

    /// <summary>The home page listings, shown when nothing was searched.</summary>
    public IReadOnlyList<Deal> Deals { get; private set; } = [];

    /// <summary>True when <see cref="Deals"/> are sale prices; false when there are none and the cheapest listings are shown instead.</summary>
    public bool DealsAreSales { get; private set; }

    /// <summary>A message when a filter value in the address is out of range.</summary>
    public string? Error { get; private set; }

    /// <summary>True when a filter is set.</summary>
    public bool HasFilters => Tier != null || MinRating != null;

    /// <summary>True when the page shows results rather than the home page.</summary>
    public bool Searched => !string.IsNullOrWhiteSpace(Q) || HasFilters;

    /// <summary>Runs the search, or loads the home page listings.</summary>
    public void OnGet()
    {
        try
        {
            if (Searched)
                // No text with a filter browses the whole catalog, as in the desktop app.
                Result = search.Search(Q, new ListingFilters(Tier, MinRating));
            else
                LoadDeals();
        }
        catch (ArgumentOutOfRangeException)
        {
            // Only reachable by editing the address: the form offers valid values only.
            Error = "That filter value is not valid. Choose one from the list.";
            Tier = null;
            MinRating = null;
        }
    }

    private void LoadDeals()
    {
        // The cheapest listings in the catalog, keeping the ones on sale. One listing per product, so a sale that
        // runs at two marketplaces does not fill the list twice.
        // shortcut: only the 300 cheapest listings are looked at, so on a huge catalog a pricier sale can be missed; fine for a front page.
        var browse = search.Search(null, ListingFilters.None, 300).Hits.DistinctBy(h => h.ProductId).ToList();
        var picks = browse.Where(h => h.OnSale).Take(DealCount).ToList();
        DealsAreSales = picks.Count > 0;
        if (!DealsAreSales)
            picks = browse.Take(DealCount).ToList();
        var deals = picks.Select(h => new Deal(h, details.GetDetail(h.ListingId)?.Average90));
        // Biggest drop first for sales; otherwise keep the cheapest-first order.
        Deals = (DealsAreSales ? deals.OrderByDescending(d => d.UnderAverage ?? 0) : deals).ToList();
    }
}
