using CatchIt.Core.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatchIt.Web.Pages;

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
        var drops = PriceDrops.Load(search, details, DealCount);
        Deals = drops.Deals;
        DealsAreSales = drops.AreSales;
    }
}
