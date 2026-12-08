using CatchIt.Core.Auth;
using CatchIt.Core.Pricing;
using CatchIt.Core.Search;

namespace CatchIt.App;

/// <summary>
/// The home window, laid out like the web home page: a search box, a few example searches, and the current price
/// drops. Each feature asks Access.Check whether the current session may use it, then opens that feature's screen
/// in its own window.
/// </summary>
/// <remarks>
/// The window has three stacked panels: the top bar (brand, the watchlist, dashboard and profile, who is logged in
/// and the Log out / Log in button), the confirmation banner (shown only for unconfirmed accounts), and the content
/// area. The content panel fills whatever space the banner leaves, so it moves down when the banner appears.
/// </remarks>
public partial class MainForm : Form
{
    private readonly UserService _users;
    private readonly Session _session;
    private readonly ConfirmationService _confirmation;
    private readonly ProfileService _profile;
    private readonly ListingSearchService _listingSearch;
    private readonly ProductDetailService _productDetails;
    private readonly WatchlistService _watchlist;
    private readonly DashboardService _dashboard;
    private readonly PriceRefreshService _priceRefresh;

    /// <summary>How many listings the home window shows, as on the web home page.</summary>
    private const int DealCount = 8;

    /// <summary>Example searches under the search box; each matches products in the demo catalog.</summary>
    private static readonly string[] Examples = ["headphones", "monitor", "keyboard", "speaker"];

    /// <summary>
    /// True when the form closed because the user logged out (or chose to log in from
    /// guest mode), meaning the app should show the login form again instead of exiting.
    /// </summary>
    public bool ReturnToLogin { get; private set; }

    /// <summary>Creates the main window for the current session.</summary>
    /// <param name="users">Used to log the user out.</param>
    /// <param name="session">Decides what the window shows and which features are allowed.</param>
    /// <param name="confirmation">Used by the banner to request and check confirmation codes.</param>
    /// <param name="profile">Handed to the profile screen so it can save name and email changes.</param>
    /// <param name="listingSearch">Handed to the search screen so it can find products and their prices.</param>
    /// <param name="productDetails">Opens a listing's detail window, and supplies the averages for the price drops.</param>
    /// <param name="watchlist">Handed to the watchlist and search screens.</param>
    /// <param name="dashboard">Handed to the dashboard screen.</param>
    /// <param name="priceRefresh">Runs the admin-only price refresh.</param>
    public MainForm(UserService users, Session session, ConfirmationService confirmation, ProfileService profile,
        ListingSearchService listingSearch, ProductDetailService productDetails, WatchlistService watchlist,
        DashboardService dashboard, PriceRefreshService priceRefresh)
    {
        _priceRefresh = priceRefresh;
        _listingSearch = listingSearch;
        _productDetails = productDetails;
        _watchlist = watchlist;
        _dashboard = dashboard;
        _users = users;
        _session = session;
        _confirmation = confirmation;
        _profile = profile;
        InitializeComponent();
        Theme.Apply(this);
        pnlTop.BackColor = Theme.Paper;
        lblTopRule.BackColor = Theme.Rule;
        pnlBanner.BackColor = Theme.TagSoft;
        // Navigation reads as plain words until hovered, like the web header.
        foreach (var nav in flowNav.Controls.OfType<Button>())
            nav.FlatAppearance.BorderSize = 0;
        foreach (var example in Examples)
            flowTry.Controls.Add(ExampleLink(example));
        SetUpDeals();
        ShowSessionState();
        Shown += (_, _) => LoadDeals();
    }

    /// <summary>
    /// Updates the top bar, the Logout / Log in button, the guest note and the confirmation
    /// banner to match the current session. Call it again after the session changes.
    /// </summary>
    private void ShowSessionState()
    {
        if (_session.IsLoggedIn)
        {
            var user = _session.CurrentUser!;
            lblUser.Text = string.IsNullOrWhiteSpace(user.Name) ? user.Email : user.Name;
            tips.SetToolTip(lblUser, $"Logged in as {user.Email}");
            btnLogout.Text = "Log out";
            lblGuestNote.Visible = false;
        }
        else
        {
            // A guest has no account to log out of, so the same button offers to log in instead.
            lblUser.Text = "Browsing as a guest";
            btnLogout.Text = "Log in";
            lblGuestNote.Visible = true;
        }

        // Unconfirmed accounts see a banner but can keep using the app.
        pnlBanner.Visible = _session.NeedsConfirmation;

        // Admin-only tools are hidden from everyone else.
        btnRefreshPrices.Visible = _session.IsAdmin;
    }

    /// <summary>
    /// Admin button: asks for confirmation, then refreshes every listing's simulated price on a
    /// background thread so the window stays responsive on the large imported catalog.
    /// </summary>
    private async void btnRefreshPrices_Click(object? sender, EventArgs e)
    {
        // The service checks too; asking here first avoids the confirmation prompt for non-admins.
        var access = Access.Check(_session, Feature.PriceRefresh);
        if (!access.Allowed)
        {
            MessageBox.Show(this, access.Reason, "Refresh prices", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var last = _priceRefresh.LastRefresh();
        var lastText = last == null
            ? "Prices have not been refreshed yet."
            : $"Last refresh: {last.RefreshedAt.ToLocalTime():g} ({last.ListingsUpdated:N0} listings).";
        var answer = MessageBox.Show(this,
            $"{lastText}\n\nRefresh every listing's price now? Prices are SIMULATED and move by up to " +
            $"{PriceRefreshService.MaxChangePercent}% each refresh. On the full catalog this can take a while.",
            "Refresh prices", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        var originalText = btnRefreshPrices.Text;
        btnRefreshPrices.Enabled = false;
        btnRefreshPrices.Text = "Refreshing prices...";
        UseWaitCursor = true;
        try
        {
            var result = await Task.Run(() => _priceRefresh.Refresh());
            MessageBox.Show(this, result.Describe(), "Refresh prices", MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            // The refresh runs in one transaction, so a failure leaves every price as it was.
            MessageBox.Show(this, $"The refresh failed and no prices were changed:\n{ex.Message}", "Refresh prices",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            btnRefreshPrices.Text = originalText;
            btnRefreshPrices.Enabled = true;
        }
    }

    /// <summary>
    /// Banner button: sends a confirmation code, then asks the user to enter it.
    /// </summary>
    private void btnConfirm_Click(object? sender, EventArgs e)
    {
        // Requesting the code also "delivers" it, which shows the simulated email window.
        var request = _confirmation.RequestCode();
        if (!request.Success)
        {
            // For example, the account was confirmed in the meantime; refresh so the banner goes away.
            MessageBox.Show(this, request.Error, "Confirm account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowSessionState();
            return;
        }

        using var confirm = new ConfirmForm(_confirmation, _session.CurrentUser!.Email);
        if (confirm.ShowDialog(this) == DialogResult.OK)
        {
            // The session now holds the confirmed user, so this hides the banner.
            ShowSessionState();
            MessageBox.Show(this, "Your account is confirmed.", "Confirm account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// Top-bar button. Logs a registered user out, or sends a guest to the login form,
    /// by ending the session and closing this window so the login form can reopen.
    /// </summary>
    private void btnLogout_Click(object? sender, EventArgs e)
    {
        _users.Logout();
        ReturnToLogin = true;
        Close();
    }

    // Every feature goes through OpenFeature so the access rules live in one place.
    private void btnSearch_Click(object? sender, EventArgs e) => OpenSearch(txtQuery.Text);
    private void OpenSearch(string query) =>
        OpenFeature(Feature.Search, "Product search", () => new SearchForm(_listingSearch, _productDetails, _watchlist, query));
    private void btnWatchlist_Click(object? sender, EventArgs e) =>
        OpenFeature(Feature.Watchlist, "Watchlist", () => new WatchlistForm(_watchlist, _productDetails, _listingSearch));
    private void btnDashboard_Click(object? sender, EventArgs e) =>
        OpenFeature(Feature.Dashboard, "Dashboard", () => new DashboardForm(_dashboard, _productDetails, _watchlist, _listingSearch));
    private void btnProfile_Click(object? sender, EventArgs e) =>
        OpenFeature(Feature.Profile, "Profile", () => new ProfileForm(_profile, _users, _session));

    /// <summary>
    /// Opens a feature's screen if the current session may use it; otherwise explains why not
    /// and, if the user agrees, returns to the login form.
    /// </summary>
    /// <param name="feature">The feature being opened, checked against <see cref="Access"/>.</param>
    /// <param name="name">Display name used in the message box titles.</param>
    /// <param name="createScreen">
    /// Creates the screen. Only called once access is allowed, so a screen that assumes a
    /// logged-in user (like the profile) is never built for a guest.
    /// </param>
    private void OpenFeature(Feature feature, string name, Func<Form> createScreen)
    {
        var access = Access.Check(_session, feature);

        if (!access.Allowed)
        {
            // Guests get an offer to log in; the session is ended so the login form starts clean.
            var answer = MessageBox.Show(this,
                $"{access.Reason}\n\nWould you like to log in now?",
                name, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (answer == DialogResult.Yes)
            {
                _users.Logout();
                ReturnToLogin = true;
                Close();
            }
            return;
        }

        using (var screen = createScreen())
            screen.ShowDialog(this);

        // A screen may have changed the session (the profile screen updates the name and email),
        // so refresh the top bar once it closes.
        ShowSessionState();
    }

    // ---- Example searches and price drops ----

    private LinkLabel ExampleLink(string text)
    {
        var link = new LinkLabel
        {
            Text = text, AutoSize = true, Margin = new Padding(4, 0, 4, 0),
            LinkColor = Theme.Link, ActiveLinkColor = Theme.Link, LinkBehavior = LinkBehavior.HoverUnderline,
        };
        link.LinkClicked += (_, _) => OpenSearch(text);
        return link;
    }

    private void SetUpDeals()
    {
        dgvDeals.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProduct", HeaderText = "Product", FillWeight = 46 });
        dgvDeals.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMarketplace", HeaderText = "Marketplace", FillWeight = 16 });
        dgvDeals.Columns.Add(new DataGridViewTextBoxColumn { Name = "colVsAverage", HeaderText = "Vs 90-day average", FillWeight = 18 });
        dgvDeals.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrice", HeaderText = "Price", FillWeight = 14 });
        foreach (DataGridViewColumn c in dgvDeals.Columns)
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvDeals.Columns["colPrice"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvDeals.Columns["colPrice"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        Theme.StyleGrid(dgvDeals);
        dgvDeals.RowTemplate.Height = 44;
        dgvDeals.CellPainting += PaintDealCell;
    }

    /// <summary>
    /// Fills the price drops, the same pick as the web home page. Run once the window is on screen, so a large
    /// catalog never delays the window itself.
    /// </summary>
    private async void LoadDeals()
    {
        lblDealsNote.Text = "Loading...";
        try
        {
            var drops = await Task.Run(() => PriceDrops.Load(_listingSearch, _productDetails, DealCount));
            if (IsDisposed) return;
            lblDeals.Text = drops.AreSales ? "Price drops right now" : "Cheapest right now";
            lblDealsNote.Text = drops.AreSales
                ? $"Each one is at least {SaleCheck.MinGap:0%} under its own 90-day average. Double-click one to open it."
                : "Nothing is on sale today, so these are the lowest prices in the catalog. Double-click one to open it.";
            foreach (var deal in drops.Deals)
            {
                var h = deal.Hit;
                var row = dgvDeals.Rows[dgvDeals.Rows.Add(
                    $"{h.ProductName}\n{h.BrandName} · {Display.TierName(h.QualityTier)}",
                    h.MarketplaceName,
                    VsAverage(deal, drops.AreSales),
                    h.CurrentPrice is { } p ? Display.Money(p) : "No price")];
                row.Tag = deal;
            }
            dgvDeals.ClearSelection();
            if (drops.Deals.Count == 0) lblDealsNote.Text = "The catalog is empty. Run CatchIt.App.exe --seed to add demo data.";
        }
        catch (Exception ex)
        {
            // The home window still works without its list; say why it is empty.
            if (!IsDisposed) lblDealsNote.Text = $"The price drops could not be loaded: {ex.Message}";
        }
    }

    /// <summary>The "Vs 90-day average" text, worded as on the web home page.</summary>
    private static string VsAverage(Deal deal, bool sales)
    {
        if (deal.UnderAverage is not { } under) return "Not enough history";
        string Percent(double v) => v.ToString("0%", System.Globalization.CultureInfo.InvariantCulture);
        return sales ? "−" + Percent(under)
            : under > 0.005 ? $"▼ {Percent(under)} under"
            : under < -0.005 ? $"▲ {Percent(-under)} over"
            : "Level";
    }

    /// <summary>
    /// Draws the product cell as a name with a muted brand line under it, the sale percentage as a yellow tag,
    /// and the price in the label face with the struck-out average beside it.
    /// </summary>
    private void PaintDealCell(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics is not { } g || dgvDeals.Rows[e.RowIndex].Tag is not Deal deal) return;
        var column = dgvDeals.Columns[e.ColumnIndex].Name;
        var box = Rectangle.Inflate(e.CellBounds, -8, 0);
        switch (column)
        {
            case "colProduct":
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                var h = deal.Hit;
                var top = new Rectangle(box.X, box.Y + 4, box.Width, box.Height / 2 - 2);
                var bottom = new Rectangle(box.X, box.Y + box.Height / 2, box.Width, box.Height / 2 - 4);
                using (var bold = new Font(dgvDeals.Font, FontStyle.Bold))
                    TextRenderer.DrawText(g, h.ProductName, bold, top, Theme.Ink, TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, $"{h.BrandName} · {Display.TierName(h.QualityTier)}", dgvDeals.Font, bottom, Theme.Muted,
                    TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
                e.Handled = true;
                break;
            }
            case "colVsAverage":
            {
                var text = e.FormattedValue as string ?? "";
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                if (text.StartsWith('−'))
                {
                    using var font = Theme.Label(10f, FontStyle.Bold);
                    var size = Theme.TagSize(g, text, font);
                    Theme.DrawTag(g, new Rectangle(box.X, box.Y + (box.Height - size.Height) / 2, size.Width, size.Height), text, font);
                }
                else
                {
                    var color = text.StartsWith('▼') ? Theme.Down : text.StartsWith('▲') ? Theme.Up : Theme.Muted;
                    TextRenderer.DrawText(g, text, dgvDeals.Font, box, color, TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
                break;
            }
            case "colPrice":
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                using var font = Theme.Label(12f, FontStyle.Bold);
                var price = e.FormattedValue as string ?? "";
                TextRenderer.DrawText(g, price, font, box, Theme.Ink, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                // On a sale, the 90-day average struck out beside the price (it is an average, not a list price).
                if (lblDeals.Text.StartsWith("Price drops") && deal.Average90 is { } avg)
                {
                    var priceWidth = TextRenderer.MeasureText(g, price, font).Width;
                    var was = new Rectangle(box.X, box.Y, box.Width - priceWidth - 4, box.Height);
                    using var struck = new Font(dgvDeals.Font, FontStyle.Strikeout);
                    TextRenderer.DrawText(g, Display.Money(avg), struck, was, Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
                break;
            }
        }
    }

    private void dgvDeals_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => OpenDeal(e.RowIndex);

    private void dgvDeals_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || dgvDeals.CurrentRow == null) return;
        e.Handled = true;
        OpenDeal(dgvDeals.CurrentRow.Index);
    }

    /// <summary>Opens a price drop's detail window. Anyone may, as with search results.</summary>
    private void OpenDeal(int rowIndex)
    {
        if (rowIndex < 0 || dgvDeals.Rows[rowIndex].Tag is not Deal deal) return;
        OpenFeature(Feature.PriceDisplay, "Product details",
            () => new ProductDetailForm(_productDetails, _listingSearch, _watchlist, deal.Hit.ListingId));
    }
}
