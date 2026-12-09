namespace CatchIt.App;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tips = new ToolTip(components);
        pnlTop = new Panel();
        tagBrand = new PriceTag();
        flowNav = new FlowLayoutPanel();
        btnWatchlist = new Button();
        btnDashboard = new Button();
        btnProfile = new Button();
        btnRefreshPrices = new Button();
        lblUser = new Label();
        btnLogout = new Button();
        lblTopRule = new Label();
        pnlBanner = new Panel();
        lblBanner = new Label();
        btnConfirm = new Button();
        pnlContent = new Panel();
        lblWelcome = new Label();
        lblIntro = new Label();
        txtQuery = new TextBox();
        btnSearch = new Button();
        flowTry = new FlowLayoutPanel();
        lblTry = new Label();
        lblDeals = new Label();
        lblDealsNote = new Label();
        dgvDeals = new DataGridView();
        lblGuestNote = new Label();
        pnlTop.SuspendLayout();
        flowNav.SuspendLayout();
        pnlBanner.SuspendLayout();
        pnlContent.SuspendLayout();
        flowTry.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDeals).BeginInit();
        SuspendLayout();
        //
        // pnlTop: brand, navigation, who is logged in, and Logout / Log in
        //
        pnlTop.Controls.Add(tagBrand);
        pnlTop.Controls.Add(flowNav);
        pnlTop.Controls.Add(lblUser);
        pnlTop.Controls.Add(btnLogout);
        pnlTop.Controls.Add(lblTopRule);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(960, 56);
        pnlTop.TabIndex = 0;
        //
        // tagBrand
        //
        tagBrand.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        tagBrand.Location = new Point(24, 13);
        tagBrand.Name = "tagBrand";
        tagBrand.TabIndex = 0;
        tagBrand.Text = "CatchIt";
        //
        // flowNav
        //
        flowNav.AutoSize = true;
        flowNav.Controls.Add(btnWatchlist);
        flowNav.Controls.Add(btnDashboard);
        flowNav.Controls.Add(btnProfile);
        flowNav.Controls.Add(btnRefreshPrices);
        flowNav.Location = new Point(150, 11);
        flowNav.Name = "flowNav";
        flowNav.TabIndex = 1;
        flowNav.WrapContents = false;
        //
        // btnWatchlist
        //
        btnWatchlist.AutoSize = true;
        btnWatchlist.Margin = new Padding(0, 0, 4, 0);
        btnWatchlist.Name = "btnWatchlist";
        btnWatchlist.Size = new Size(84, 34);
        btnWatchlist.TabIndex = 0;
        btnWatchlist.Text = "Watchlist";
        btnWatchlist.Click += btnWatchlist_Click;
        //
        // btnDashboard
        //
        btnDashboard.AutoSize = true;
        btnDashboard.Margin = new Padding(0, 0, 4, 0);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(90, 34);
        btnDashboard.TabIndex = 1;
        btnDashboard.Text = "Dashboard";
        btnDashboard.Click += btnDashboard_Click;
        //
        // btnProfile
        //
        btnProfile.AutoSize = true;
        btnProfile.Margin = new Padding(0, 0, 4, 0);
        btnProfile.Name = "btnProfile";
        btnProfile.Size = new Size(70, 34);
        btnProfile.TabIndex = 2;
        btnProfile.Text = "Profile";
        btnProfile.Click += btnProfile_Click;
        //
        // btnRefreshPrices: only administrators see it
        //
        btnRefreshPrices.AutoSize = true;
        btnRefreshPrices.Margin = new Padding(0);
        btnRefreshPrices.Name = "btnRefreshPrices";
        btnRefreshPrices.Size = new Size(110, 34);
        btnRefreshPrices.TabIndex = 3;
        btnRefreshPrices.Text = "Refresh prices";
        btnRefreshPrices.Visible = false;
        btnRefreshPrices.Click += btnRefreshPrices_Click;
        //
        // lblUser
        //
        lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUser.AutoEllipsis = true;
        lblUser.ForeColor = SystemColors.GrayText;
        lblUser.Location = new Point(520, 11);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(316, 34);
        lblUser.TabIndex = 2;
        lblUser.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnLogout
        //
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(844, 12);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(92, 32);
        btnLogout.TabIndex = 3;
        btnLogout.Text = "Log out";
        btnLogout.Click += btnLogout_Click;
        //
        // lblTopRule: the line under the header
        //
        lblTopRule.BackColor = SystemColors.ControlLight;
        lblTopRule.Dock = DockStyle.Bottom;
        lblTopRule.Name = "lblTopRule";
        lblTopRule.Size = new Size(960, 1);
        lblTopRule.TabIndex = 4;
        //
        // pnlBanner
        //
        pnlBanner.BackColor = Color.FromArgb(255, 245, 194);
        pnlBanner.Controls.Add(lblBanner);
        pnlBanner.Controls.Add(btnConfirm);
        pnlBanner.Dock = DockStyle.Top;
        pnlBanner.Location = new Point(0, 56);
        pnlBanner.Name = "pnlBanner";
        pnlBanner.Size = new Size(960, 48);
        pnlBanner.TabIndex = 1;
        pnlBanner.Visible = false;
        //
        // lblBanner
        //
        lblBanner.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblBanner.Location = new Point(24, 0);
        lblBanner.Name = "lblBanner";
        lblBanner.Size = new Size(760, 48);
        lblBanner.TabIndex = 0;
        lblBanner.Text = "Your account isn't confirmed yet. You can keep using CatchIt while you confirm it.";
        lblBanner.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnConfirm
        //
        btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnConfirm.Location = new Point(796, 8);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(140, 32);
        btnConfirm.TabIndex = 1;
        btnConfirm.Text = "Confirm account";
        btnConfirm.Click += btnConfirm_Click;
        //
        // pnlContent
        //
        pnlContent.Controls.Add(lblWelcome);
        pnlContent.Controls.Add(lblIntro);
        pnlContent.Controls.Add(txtQuery);
        pnlContent.Controls.Add(btnSearch);
        pnlContent.Controls.Add(flowTry);
        pnlContent.Controls.Add(lblDeals);
        pnlContent.Controls.Add(lblDealsNote);
        pnlContent.Controls.Add(dgvDeals);
        pnlContent.Controls.Add(lblGuestNote);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 56);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(960, 604);
        pnlContent.TabIndex = 2;
        //
        // lblWelcome
        //
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Bahnschrift", 22F, FontStyle.Bold);
        lblWelcome.Location = new Point(22, 24);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Is it actually a good price?";
        //
        // lblIntro
        //
        lblIntro.ForeColor = SystemColors.GrayText;
        lblIntro.Location = new Point(24, 68);
        lblIntro.Name = "lblIntro";
        lblIntro.Size = new Size(900, 22);
        lblIntro.TabIndex = 1;
        lblIntro.Text = "Search a product to see its price history, the lowest price it has had, and every marketplace selling it.";
        //
        // txtQuery
        //
        txtQuery.Font = new Font("Segoe UI", 13F);
        txtQuery.Location = new Point(24, 100);
        txtQuery.Name = "txtQuery";
        txtQuery.PlaceholderText = "Product, brand or model";
        txtQuery.Size = new Size(756, 31);
        txtQuery.TabIndex = 2;
        //
        // btnSearch
        //
        btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSearch.Location = new Point(792, 99);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(144, 33);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Search";
        btnSearch.Click += btnSearch_Click;
        //
        // flowTry: "Try" and a few example searches, added by code
        //
        flowTry.AutoSize = true;
        flowTry.Controls.Add(lblTry);
        flowTry.Location = new Point(24, 140);
        flowTry.Name = "flowTry";
        flowTry.TabIndex = 4;
        flowTry.WrapContents = false;
        //
        // lblTry
        //
        lblTry.AutoSize = true;
        lblTry.ForeColor = SystemColors.GrayText;
        lblTry.Margin = new Padding(0, 0, 4, 0);
        lblTry.Name = "lblTry";
        lblTry.TabIndex = 0;
        lblTry.Text = "Try";
        //
        // lblDeals
        //
        lblDeals.AutoSize = true;
        lblDeals.Font = new Font("Bahnschrift", 14F, FontStyle.Bold);
        lblDeals.Location = new Point(22, 184);
        lblDeals.Name = "lblDeals";
        lblDeals.TabIndex = 5;
        lblDeals.Text = "Price drops right now";
        //
        // lblDealsNote
        //
        lblDealsNote.ForeColor = SystemColors.GrayText;
        lblDealsNote.Location = new Point(24, 212);
        lblDealsNote.Name = "lblDealsNote";
        lblDealsNote.Size = new Size(912, 20);
        lblDealsNote.TabIndex = 6;
        //
        // dgvDeals
        //
        dgvDeals.AllowUserToAddRows = false;
        dgvDeals.AllowUserToDeleteRows = false;
        dgvDeals.AllowUserToResizeRows = false;
        dgvDeals.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDeals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDeals.Location = new Point(24, 238);
        dgvDeals.MultiSelect = false;
        dgvDeals.Name = "dgvDeals";
        dgvDeals.ReadOnly = true;
        dgvDeals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDeals.Size = new Size(912, 312);
        dgvDeals.TabIndex = 7;
        dgvDeals.CellDoubleClick += dgvDeals_CellDoubleClick;
        dgvDeals.KeyDown += dgvDeals_KeyDown;
        //
        // lblGuestNote
        //
        lblGuestNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblGuestNote.ForeColor = SystemColors.GrayText;
        lblGuestNote.Location = new Point(24, 560);
        lblGuestNote.Name = "lblGuestNote";
        lblGuestNote.Size = new Size(912, 36);
        lblGuestNote.TabIndex = 8;
        lblGuestNote.Text = "You are browsing as a guest. The watchlist, dashboard and profile need an account because they save your data.";
        //
        // MainForm
        //
        AcceptButton = btnSearch;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 660);
        Controls.Add(pnlContent);
        Controls.Add(pnlBanner);
        Controls.Add(pnlTop);
        MinimumSize = new Size(820, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CatchIt";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        flowNav.ResumeLayout(false);
        flowNav.PerformLayout();
        pnlBanner.ResumeLayout(false);
        flowTry.ResumeLayout(false);
        flowTry.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDeals).EndInit();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private ToolTip tips;
    private Panel pnlTop;
    private PriceTag tagBrand;
    private FlowLayoutPanel flowNav;
    private Button btnWatchlist;
    private Button btnDashboard;
    private Button btnProfile;
    private Button btnRefreshPrices;
    private Label lblUser;
    private Button btnLogout;
    private Label lblTopRule;
    private Panel pnlBanner;
    private Label lblBanner;
    private Button btnConfirm;
    private Panel pnlContent;
    private Label lblWelcome;
    private Label lblIntro;
    private TextBox txtQuery;
    private Button btnSearch;
    private FlowLayoutPanel flowTry;
    private Label lblTry;
    private Label lblDeals;
    private Label lblDealsNote;
    private DataGridView dgvDeals;
    private Label lblGuestNote;
}
