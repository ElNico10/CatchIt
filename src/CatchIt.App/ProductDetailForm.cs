using System.Globalization;
using CatchIt.Core;
using CatchIt.Core.Pricing;
using CatchIt.Core.Search;

namespace CatchIt.App;

/// <summary>
/// The detail window for one listing (user stories #7, #8, #12, #18 and #21), laid out like the web product page:
/// a price box with the On Sale tag, a plain-words verdict and the watchlist and target price; the lowest, highest and
/// 90-day average prices; the price history chart with selectable time ranges; every marketplace selling the product;
/// up to three suggested alternatives; and the simulated-data notice.
/// </summary>
/// <remarks>
/// Everything is loaded once, when the window is created, from a few indexed lookups. Prices, seller ratings
/// and price history are SIMULATED demo data, and the window says so. Double-clicking (or pressing Enter on) another
/// marketplace or an alternative opens its own detail window.
/// </remarks>
public partial class ProductDetailForm : Form
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private readonly ProductDetailService _service;
    private readonly ListingSearchService _search;
    private readonly WatchlistService _watchlist;
    private readonly ProductDetail? _detail;
    private readonly DateOnly _today;

    // Set while the code itself checks a range button, so that does not redraw the chart twice.
    private bool _settingRange;

    /// <summary>Creates the window for a listing.</summary>
    /// <param name="service">Supplies the listing's details.</param>
    /// <param name="search">Lists the other marketplaces selling the same product.</param>
    /// <param name="watchlist">Used by the watchlist button and the target price.</param>
    /// <param name="listingId">The listing to show, as listed by the search screen.</param>
    public ProductDetailForm(ProductDetailService service, ListingSearchService search, WatchlistService watchlist, long listingId)
    {
        _service = service;
        _search = search;
        _watchlist = watchlist;
        _today = service.Today;
        InitializeComponent();
        Theme.Apply(this);
        flowBuy.BackColor = Theme.Panel;
        lblRule.BackColor = Theme.Rule2;
        foreach (var range in flowRange.Controls.OfType<RadioButton>())
            Theme.StyleButton(range, primary: false);
        SetUpGrids();
        // A grid selects its first row when shown; nothing is chosen yet, so clear it.
        Shown += (_, _) => { dgvOffers.ClearSelection(); dgvAlternatives.ClearSelection(); };
        lblDisclaimer.Text = Disclaimer.SimulatedData;

        _detail = service.GetDetail(listingId);
        if (_detail == null)
        {
            // The listing disappeared (for example the catalog was reloaded): say so instead of showing blanks.
            lblTitle.Text = "This listing is no longer available.";
            foreach (Control c in Controls)
                c.Visible = c == lblTitle || c == lblDisclaimer || c == btnClose;
            return;
        }

        ShowListing(_detail);
        ShowFacts(_detail);
        ShowWatch();
        ShowOffers(_detail.Listing);
        ShowAlternatives(_detail.Alternatives);

        // Open on the longest range the history actually covers (12 months when there is that much).
        _settingRange = true;
        RangeButton(PriceChartMath.DefaultRange(_detail.History, _today)).Checked = true;
        _settingRange = false;
        ShowRangeState();
        ShowChart();
    }

    // ---- The listing ----

    private void ShowListing(ProductDetail d)
    {
        var listing = d.Listing;
        Text = $"CatchIt - {listing.ProductName}";
        lblTitle.Text = listing.ProductName;
        tips.SetToolTip(lblTitle, listing.ProductName); // the full name, since long titles are cut to two lines

        var parts = new List<string> { $"{listing.BrandName} · {Display.TierName(listing.QualityTier)} brand" };
        if (!string.IsNullOrEmpty(d.Category)) parts.Add(d.Category);
        if (d.ProductRating is { } r)
            parts.Add($"★ {r.ToString("0.0", Invariant)} from {d.RatingCount ?? 0:N0} reviews");
        lblSubtitle.Text = string.Join("   ·   ", parts);
        tips.SetToolTip(lblSubtitle, lblSubtitle.Text);

        lblWhere.Text = $"At {listing.MarketplaceName} · seller ★ {listing.SellerRating.ToString("0.0", Invariant)} (simulated)";

        // A listing with no price says so, rather than showing a misleading number (story #6).
        lblPrice.Text = listing.CurrentPrice is { } price ? Display.Money(price) : "Price unavailable";
        if (listing.CurrentPrice == null) lblPrice.Font = Theme.Label(16f, FontStyle.Bold);
        tagSale.Visible = listing.OnSale;
        tips.SetToolTip(tagSale, $"At least {SaleCheck.MinGap:P0} below its {SaleCheck.AverageDays}-day average price.");

        // The verdict answers "is this a good price?" in words; the colour only backs up what the words say.
        var verdict = PriceVerdict.For(listing.CurrentPrice, d.Average90, d.Extremes?.LowPrice);
        lblVerdict.Visible = lblVerdictDetail.Visible = verdict != null;
        if (verdict != null)
        {
            lblVerdict.Text = verdict.Headline;
            lblVerdict.ForeColor = verdict.Kind switch
            {
                VerdictKind.Lowest or VerdictKind.Sale => Theme.Down,
                VerdictKind.High => Theme.Up,
                _ => Theme.Ink,
            };
            lblVerdictDetail.Text = verdict.Detail;
        }
    }

    /// <summary>The three numbers above the chart: lowest ever, highest ever, 90-day average.</summary>
    private void ShowFacts(ProductDetail d)
    {
        flowFacts.Controls.Clear();
        if (d.Extremes is { } x)
        {
            flowFacts.Controls.Add(Fact("Lowest ever", Display.Money(x.LowPrice), Display.Date(x.LowDate)));
            flowFacts.Controls.Add(Fact("Highest ever", Display.Money(x.HighPrice), Display.Date(x.HighDate)));
        }
        flowFacts.Controls.Add(d.Average90 is { } avg
            ? Fact($"{SaleCheck.AverageDays}-day average", Display.Money(avg), $"at {d.Listing.MarketplaceName}")
            : Fact($"{SaleCheck.AverageDays}-day average", "Not enough history", ""));
    }

    private Panel Fact(string caption, string value, string when)
    {
        var panel = new Panel { Size = new Size(196, 66), Margin = new Padding(0, 0, 6, 0) };
        panel.Controls.Add(new Label { Text = caption, AutoSize = true, ForeColor = Theme.Muted, Location = new Point(0, 0) });
        panel.Controls.Add(new Label
        {
            Text = value, AutoSize = true, Location = new Point(-2, 18), ForeColor = Theme.Ink,
            Font = value.StartsWith('$') ? Theme.Label(17f, FontStyle.Bold) : Theme.Label(11f),
        });
        panel.Controls.Add(new Label { Text = when, AutoSize = true, ForeColor = Theme.Muted, Location = new Point(0, 46) });
        return panel;
    }

    // ---- The watchlist and target price ----

    /// <summary>
    /// Shows the watchlist button and, when the product is watched, the target price. Guests see "Add" too; clicking
    /// it explains they need to log in.
    /// </summary>
    private void ShowWatch()
    {
        var productId = _detail!.Listing.ProductId;
        var watched = _watchlist.IsWatching(productId)
            ? _watchlist.List().FirstOrDefault(w => w.ProductId == productId)
            : null;
        btnWatch.Text = watched != null ? "Remove from watchlist" : "Add to watchlist";
        Theme.StyleButton(btnWatch, primary: watched == null);
        lblTargetCaption.Visible = flowTarget.Visible = watched != null;
        txtTarget.Text = watched?.TargetPrice?.ToString("0.00", Invariant) ?? "";
        AcceptButton = watched != null ? btnSaveTarget : null;
    }

    private void btnWatch_Click(object? sender, EventArgs e)
    {
        var productId = _detail!.Listing.ProductId;
        ShowResult(_watchlist.IsWatching(productId) ? _watchlist.Remove(productId) : _watchlist.Add(productId));
        ShowWatch();
    }

    private void btnSaveTarget_Click(object? sender, EventArgs e)
    {
        // An empty box clears the target; anything else must read as a price.
        var text = txtTarget.Text.Trim().TrimStart('$');
        double? target = null;
        if (text.Length > 0)
        {
            if (!double.TryParse(text, NumberStyles.Number, Invariant, out var value))
            {
                ShowResult(new WatchlistResult(false, "Enter the target as a price, such as 49.99."));
                return;
            }
            target = value;
        }
        ShowResult(_watchlist.SetTargetPrice(_detail!.Listing.ProductId, target));
        ShowWatch();
    }

    private void ShowResult(WatchlistResult result)
    {
        lblWatchStatus.ForeColor = result.Success ? Theme.Down : Theme.Up;
        lblWatchStatus.Text = result.Message;
    }

    // ---- The chart ----

    private RadioButton RangeButton(ChartRange range) => range switch
    {
        ChartRange.ThreeMonths => rbThreeMonths,
        ChartRange.SixMonths => rbSixMonths,
        ChartRange.TwelveMonths => rbTwelveMonths,
        _ => rbAll,
    };

    private ChartRange SelectedRange() =>
        Enum.Parse<ChartRange>((string)flowRange.Controls.OfType<RadioButton>().First(b => b.Checked).Tag!);

    /// <summary>A range button was checked: redraw the chart for that period only.</summary>
    private void range_CheckedChanged(object? sender, EventArgs e)
    {
        ShowRangeState();
        if (_settingRange || sender is not RadioButton { Checked: true }) return;
        ShowChart();
    }

    /// <summary>The checked range is black with white text, like the web's segmented control.</summary>
    private void ShowRangeState()
    {
        foreach (var b in flowRange.Controls.OfType<RadioButton>())
            b.ForeColor = b.Checked ? Theme.Paper : Theme.Ink;
    }

    private void ShowChart()
    {
        if (_detail == null) return;
        chart.SetData(PriceChartMath.Filter(_detail.History, SelectedRange(), _today), _detail.Average90);
    }

    // ---- Other marketplaces and alternatives ----

    private void SetUpGrids()
    {
        AddColumn(dgvOffers, "colMarketplace", "Marketplace", 40);
        AddColumn(dgvOffers, "colSeller", "Seller", 18);
        AddColumn(dgvOffers, "colDifference", "Difference", 22, right: true);
        AddColumn(dgvOffers, "colOfferPrice", "Price", 20, right: true);
        AddColumn(dgvAlternatives, "colAltProduct", "Product", 50);
        AddColumn(dgvAlternatives, "colWhy", "Why", 30);
        AddColumn(dgvAlternatives, "colAltPrice", "Price", 20, right: true);
        Theme.StyleGrid(dgvOffers);
        Theme.StyleGrid(dgvAlternatives);
    }

    private static void AddColumn(DataGridView grid, string name, string header, int weight, bool right = false)
    {
        var column = new DataGridViewTextBoxColumn { Name = name, HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable };
        if (right)
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        grid.Columns.Add(column);
    }

    /// <summary>Every marketplace selling this product, cheapest first, with how much more each costs than the cheapest.</summary>
    private void ShowOffers(ListingHit current)
    {
        var offers = _search.ListingsForProduct(current.ProductId);
        if (offers.Count == 0) offers = [current];
        var cheapest = offers.Min(o => o.CurrentPrice);
        lblOffersNote.Text = $"{offers.Count} {(offers.Count == 1 ? "marketplace sells" : "marketplaces sell")} this product. Cheapest first.";

        foreach (var o in offers)
        {
            var here = o.ListingId == current.ListingId;
            var difference = o.CurrentPrice is { } p && cheapest is { } c ? (p <= c ? "Cheapest" : "+" + Display.Money(p - c)) : "";
            var row = dgvOffers.Rows[dgvOffers.Rows.Add(
                here ? $"{o.MarketplaceName} (viewing)" : o.MarketplaceName,
                "★ " + o.SellerRating.ToString("0.0", Invariant),
                difference,
                o.CurrentPrice is { } price ? Display.Money(price) : "No price")];
            row.Tag = o.ListingId;
            if (here) row.DefaultCellStyle.Font = new Font(dgvOffers.Font, FontStyle.Bold);
            row.Cells["colDifference"].Style.ForeColor = difference == "Cheapest" ? Theme.Down : Theme.Muted;
        }
        dgvOffers.ClearSelection();

        if (offers.Count > 1 && cheapest is { } low && current.CurrentPrice > low)
        {
            lblElsewhere.Text = $"{Display.Money(low)} elsewhere. See Compare marketplaces below.";
            lblElsewhere.Visible = true;
        }
    }

    private void ShowAlternatives(IReadOnlyList<AlternativeSuggestion> alternatives)
    {
        lblNoAlternatives.Visible = alternatives.Count == 0;
        dgvAlternatives.Visible = lblAlternativesNote.Visible = alternatives.Count > 0;
        foreach (var alt in alternatives)
        {
            var row = dgvAlternatives.Rows[dgvAlternatives.Rows.Add(alt.ProductName, string.Join(", ", alt.Tags), Display.Money(alt.Price))];
            row.Tag = alt.ListingId;
            row.Cells["colAltProduct"].ToolTipText =
                $"{alt.ProductName}\n{alt.BrandName} · {Display.TierName(alt.QualityTier)} · at {alt.MarketplaceName}"
                + (alt.Rating is { } r ? $" · ★ {r.ToString("0.0", Invariant)} ({alt.RatingCount ?? 0:N0})" : "")
                + "\nDouble-click to open it.";
        }
        dgvAlternatives.ClearSelection();
    }

    private void dgvOffers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => OpenRow(dgvOffers, e.RowIndex);
    private void dgvAlternatives_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => OpenRow(dgvAlternatives, e.RowIndex);

    private void dgvOffers_KeyDown(object? sender, KeyEventArgs e) => OpenOnEnter(dgvOffers, e);
    private void dgvAlternatives_KeyDown(object? sender, KeyEventArgs e) => OpenOnEnter(dgvAlternatives, e);

    private void OpenOnEnter(DataGridView grid, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || grid.CurrentRow == null) return;
        e.Handled = true;
        OpenRow(grid, grid.CurrentRow.Index);
    }

    /// <summary>Opens the listing in a grid row, unless it is the one already on screen.</summary>
    private void OpenRow(DataGridView grid, int rowIndex)
    {
        if (rowIndex < 0 || grid.Rows[rowIndex].Tag is not long listingId || listingId == _detail?.Listing.ListingId) return;
        using var window = new ProductDetailForm(_service, _search, _watchlist, listingId);
        window.ShowDialog(this);
        // The other window may have changed the watchlist for this same product.
        ShowWatch();
    }
}
