namespace CatchIt.App;

partial class ProductDetailForm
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
        lblTitle = new Label();
        lblSubtitle = new Label();
        flowBuy = new FlowLayoutPanel();
        lblWhere = new Label();
        lblPrice = new Label();
        tagSale = new PriceTag();
        lblVerdict = new Label();
        lblVerdictDetail = new Label();
        lblElsewhere = new Label();
        lblRule = new Label();
        btnWatch = new Button();
        lblTargetCaption = new Label();
        flowTarget = new FlowLayoutPanel();
        txtTarget = new TextBox();
        btnSaveTarget = new Button();
        lblWatchStatus = new Label();
        flowFacts = new FlowLayoutPanel();
        lblHistory = new Label();
        flowRange = new FlowLayoutPanel();
        rbThreeMonths = new RadioButton();
        rbSixMonths = new RadioButton();
        rbTwelveMonths = new RadioButton();
        rbAll = new RadioButton();
        chart = new PriceChart();
        lblLegend = new Label();
        lblOffers = new Label();
        lblOffersNote = new Label();
        dgvOffers = new DataGridView();
        lblAlternatives = new Label();
        lblAlternativesNote = new Label();
        dgvAlternatives = new DataGridView();
        lblNoAlternatives = new Label();
        lblDisclaimer = new Label();
        btnClose = new Button();
        flowBuy.SuspendLayout();
        flowTarget.SuspendLayout();
        flowRange.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOffers).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvAlternatives).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoEllipsis = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Location = new Point(32, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(928, 60);
        lblTitle.TabIndex = 0;
        lblTitle.TextAlign = ContentAlignment.BottomLeft; // a one-line title sits on the subtitle, not above a gap
        //
        // lblSubtitle
        //
        lblSubtitle.AutoEllipsis = true;
        lblSubtitle.ForeColor = SystemColors.GrayText;
        lblSubtitle.Location = new Point(32, 80);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(928, 20);
        lblSubtitle.TabIndex = 1;
        //
        // flowBuy: the price box. A top-down flow, so hidden parts (no sale, not watching) leave no gap.
        //
        flowBuy.Controls.Add(lblWhere);
        flowBuy.Controls.Add(lblPrice);
        flowBuy.Controls.Add(tagSale);
        flowBuy.Controls.Add(lblVerdict);
        flowBuy.Controls.Add(lblVerdictDetail);
        flowBuy.Controls.Add(lblElsewhere);
        flowBuy.Controls.Add(lblRule);
        flowBuy.Controls.Add(btnWatch);
        flowBuy.Controls.Add(lblTargetCaption);
        flowBuy.Controls.Add(flowTarget);
        flowBuy.Controls.Add(lblWatchStatus);
        flowBuy.FlowDirection = FlowDirection.TopDown;
        flowBuy.Location = new Point(32, 116);
        flowBuy.Name = "flowBuy";
        flowBuy.Padding = new Padding(14, 12, 14, 12);
        flowBuy.Size = new Size(300, 366);
        flowBuy.TabIndex = 2;
        flowBuy.WrapContents = false;
        //
        // lblWhere
        //
        lblWhere.AutoSize = true;
        lblWhere.ForeColor = SystemColors.GrayText;
        lblWhere.Margin = new Padding(0, 0, 0, 2);
        lblWhere.MaximumSize = new Size(270, 0);
        lblWhere.Name = "lblWhere";
        lblWhere.TabIndex = 0;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Font = new Font("Bahnschrift", 28F, FontStyle.Bold);
        lblPrice.Margin = new Padding(0, 0, 0, 4);
        lblPrice.Name = "lblPrice";
        lblPrice.TabIndex = 1;
        //
        // tagSale
        //
        tagSale.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
        tagSale.Margin = new Padding(0, 0, 0, 8);
        tagSale.Name = "tagSale";
        tagSale.TabIndex = 2;
        tagSale.Text = "On Sale";
        tagSale.Visible = false;
        //
        // lblVerdict
        //
        lblVerdict.AutoSize = true;
        lblVerdict.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblVerdict.Margin = new Padding(0, 2, 0, 0);
        lblVerdict.MaximumSize = new Size(270, 0);
        lblVerdict.Name = "lblVerdict";
        lblVerdict.TabIndex = 3;
        //
        // lblVerdictDetail
        //
        lblVerdictDetail.AutoSize = true;
        lblVerdictDetail.ForeColor = SystemColors.GrayText;
        lblVerdictDetail.Margin = new Padding(0, 2, 0, 6);
        lblVerdictDetail.MaximumSize = new Size(270, 0);
        lblVerdictDetail.Name = "lblVerdictDetail";
        lblVerdictDetail.TabIndex = 4;
        //
        // lblElsewhere
        //
        lblElsewhere.AutoSize = true;
        lblElsewhere.Margin = new Padding(0, 0, 0, 6);
        lblElsewhere.MaximumSize = new Size(270, 0);
        lblElsewhere.Name = "lblElsewhere";
        lblElsewhere.TabIndex = 5;
        lblElsewhere.Visible = false;
        //
        // lblRule: a one-pixel line between the price and the watchlist controls
        //
        lblRule.BackColor = SystemColors.ControlLight;
        lblRule.Margin = new Padding(0, 6, 0, 12);
        lblRule.Name = "lblRule";
        lblRule.Size = new Size(270, 1);
        lblRule.TabIndex = 6;
        //
        // btnWatch
        //
        btnWatch.Margin = new Padding(0, 0, 0, 8);
        btnWatch.Name = "btnWatch";
        btnWatch.Size = new Size(270, 34);
        btnWatch.TabIndex = 7;
        btnWatch.Text = "Add to watchlist";
        btnWatch.Click += btnWatch_Click;
        //
        // lblTargetCaption
        //
        lblTargetCaption.AutoSize = true;
        lblTargetCaption.Margin = new Padding(0, 4, 0, 4);
        lblTargetCaption.MaximumSize = new Size(270, 0);
        lblTargetCaption.Name = "lblTargetCaption";
        lblTargetCaption.TabIndex = 8;
        lblTargetCaption.Text = "Target price. The dashboard shows this product once it costs this much or less.";
        //
        // flowTarget
        //
        flowTarget.AutoSize = true;
        flowTarget.Controls.Add(txtTarget);
        flowTarget.Controls.Add(btnSaveTarget);
        flowTarget.Margin = new Padding(0);
        flowTarget.Name = "flowTarget";
        flowTarget.TabIndex = 9;
        flowTarget.WrapContents = false;
        //
        // txtTarget
        //
        txtTarget.Font = new Font("Bahnschrift", 12F);
        txtTarget.Margin = new Padding(0, 0, 8, 0);
        txtTarget.Name = "txtTarget";
        txtTarget.PlaceholderText = "0.00";
        txtTarget.Size = new Size(120, 27);
        txtTarget.TabIndex = 0;
        tips.SetToolTip(txtTarget, "Leave empty and save to remove the target.");
        //
        // btnSaveTarget
        //
        btnSaveTarget.Margin = new Padding(0);
        btnSaveTarget.Name = "btnSaveTarget";
        btnSaveTarget.Size = new Size(142, 29);
        btnSaveTarget.TabIndex = 1;
        btnSaveTarget.Text = "Save target";
        btnSaveTarget.Click += btnSaveTarget_Click;
        //
        // lblWatchStatus
        //
        lblWatchStatus.AutoSize = true;
        lblWatchStatus.Margin = new Padding(0, 8, 0, 0);
        lblWatchStatus.MaximumSize = new Size(270, 0);
        lblWatchStatus.Name = "lblWatchStatus";
        lblWatchStatus.TabIndex = 10;
        //
        // flowFacts: lowest, highest and 90-day average, filled in by code
        //
        flowFacts.Location = new Point(360, 116);
        flowFacts.Name = "flowFacts";
        flowFacts.Size = new Size(600, 66);
        flowFacts.TabIndex = 3;
        flowFacts.WrapContents = false;
        //
        // lblHistory
        //
        lblHistory.AutoSize = true;
        lblHistory.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        lblHistory.Location = new Point(358, 198);
        lblHistory.Name = "lblHistory";
        lblHistory.TabIndex = 4;
        lblHistory.Text = "Price history";
        //
        // flowRange: a segmented control, right-aligned above the chart
        //
        flowRange.AutoSize = true;
        flowRange.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        flowRange.Controls.Add(rbThreeMonths);
        flowRange.Controls.Add(rbSixMonths);
        flowRange.Controls.Add(rbTwelveMonths);
        flowRange.Controls.Add(rbAll);
        flowRange.Location = new Point(658, 194);
        flowRange.Name = "flowRange";
        flowRange.TabIndex = 5;
        flowRange.WrapContents = false;
        //
        // rbThreeMonths
        //
        rbThreeMonths.Appearance = Appearance.Button;
        rbThreeMonths.Margin = new Padding(0);
        rbThreeMonths.Name = "rbThreeMonths";
        rbThreeMonths.Size = new Size(76, 28);
        rbThreeMonths.TabIndex = 0;
        rbThreeMonths.Tag = "ThreeMonths";
        rbThreeMonths.Text = "3 months";
        rbThreeMonths.TextAlign = ContentAlignment.MiddleCenter;
        rbThreeMonths.CheckedChanged += range_CheckedChanged;
        //
        // rbSixMonths
        //
        rbSixMonths.Appearance = Appearance.Button;
        rbSixMonths.Margin = new Padding(0);
        rbSixMonths.Name = "rbSixMonths";
        rbSixMonths.Size = new Size(76, 28);
        rbSixMonths.TabIndex = 1;
        rbSixMonths.Tag = "SixMonths";
        rbSixMonths.Text = "6 months";
        rbSixMonths.TextAlign = ContentAlignment.MiddleCenter;
        rbSixMonths.CheckedChanged += range_CheckedChanged;
        //
        // rbTwelveMonths
        //
        rbTwelveMonths.Appearance = Appearance.Button;
        rbTwelveMonths.Margin = new Padding(0);
        rbTwelveMonths.Name = "rbTwelveMonths";
        rbTwelveMonths.Size = new Size(82, 28);
        rbTwelveMonths.TabIndex = 2;
        rbTwelveMonths.Tag = "TwelveMonths";
        rbTwelveMonths.Text = "12 months";
        rbTwelveMonths.TextAlign = ContentAlignment.MiddleCenter;
        rbTwelveMonths.CheckedChanged += range_CheckedChanged;
        //
        // rbAll
        //
        rbAll.Appearance = Appearance.Button;
        rbAll.Margin = new Padding(0);
        rbAll.Name = "rbAll";
        rbAll.Size = new Size(66, 28);
        rbAll.TabIndex = 3;
        rbAll.Tag = "All";
        rbAll.Text = "All";
        rbAll.TextAlign = ContentAlignment.MiddleCenter;
        rbAll.CheckedChanged += range_CheckedChanged;
        //
        // chart
        //
        chart.Location = new Point(360, 228);
        chart.Name = "chart";
        chart.Size = new Size(600, 232);
        chart.TabIndex = 6;
        //
        // lblLegend
        //
        lblLegend.ForeColor = SystemColors.GrayText;
        lblLegend.Location = new Point(360, 464);
        lblLegend.Name = "lblLegend";
        lblLegend.Size = new Size(600, 20);
        lblLegend.TabIndex = 7;
        lblLegend.Text = "Black line: price.  Dashed: 90-day average.  Shaded: named sale periods.  Yellow dot: today.";
        //
        // lblOffers
        //
        lblOffers.AutoSize = true;
        lblOffers.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        lblOffers.Location = new Point(30, 500);
        lblOffers.Name = "lblOffers";
        lblOffers.TabIndex = 8;
        lblOffers.Text = "Compare marketplaces";
        //
        // lblOffersNote
        //
        lblOffersNote.ForeColor = SystemColors.GrayText;
        lblOffersNote.Location = new Point(32, 524);
        lblOffersNote.Name = "lblOffersNote";
        lblOffersNote.Size = new Size(450, 20);
        lblOffersNote.TabIndex = 9;
        //
        // dgvOffers
        //
        dgvOffers.AllowUserToAddRows = false;
        dgvOffers.AllowUserToDeleteRows = false;
        dgvOffers.AllowUserToResizeRows = false;
        dgvOffers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOffers.Location = new Point(32, 548);
        dgvOffers.MultiSelect = false;
        dgvOffers.Name = "dgvOffers";
        dgvOffers.ReadOnly = true;
        dgvOffers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOffers.Size = new Size(450, 136);
        dgvOffers.TabIndex = 10;
        dgvOffers.CellDoubleClick += dgvOffers_CellDoubleClick;
        dgvOffers.KeyDown += dgvOffers_KeyDown;
        //
        // lblAlternatives
        //
        lblAlternatives.AutoSize = true;
        lblAlternatives.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        lblAlternatives.Location = new Point(508, 500);
        lblAlternatives.Name = "lblAlternatives";
        lblAlternatives.TabIndex = 11;
        lblAlternatives.Text = "Alternatives";
        //
        // lblAlternativesNote
        //
        lblAlternativesNote.ForeColor = SystemColors.GrayText;
        lblAlternativesNote.Location = new Point(510, 524);
        lblAlternativesNote.Name = "lblAlternativesNote";
        lblAlternativesNote.Size = new Size(450, 20);
        lblAlternativesNote.TabIndex = 12;
        lblAlternativesNote.Text = "Suggested from brand tier, reviews and last year's prices.";
        //
        // dgvAlternatives
        //
        dgvAlternatives.AllowUserToAddRows = false;
        dgvAlternatives.AllowUserToDeleteRows = false;
        dgvAlternatives.AllowUserToResizeRows = false;
        dgvAlternatives.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAlternatives.Location = new Point(510, 548);
        dgvAlternatives.MultiSelect = false;
        dgvAlternatives.Name = "dgvAlternatives";
        dgvAlternatives.ReadOnly = true;
        dgvAlternatives.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAlternatives.Size = new Size(450, 136);
        dgvAlternatives.TabIndex = 13;
        dgvAlternatives.CellDoubleClick += dgvAlternatives_CellDoubleClick;
        dgvAlternatives.KeyDown += dgvAlternatives_KeyDown;
        //
        // lblNoAlternatives
        //
        lblNoAlternatives.ForeColor = SystemColors.GrayText;
        lblNoAlternatives.Location = new Point(510, 548);
        lblNoAlternatives.Name = "lblNoAlternatives";
        lblNoAlternatives.Size = new Size(450, 40);
        lblNoAlternatives.TabIndex = 14;
        lblNoAlternatives.Text = "Nothing cheaper, better reviewed or likely to drop soon in the same category.";
        lblNoAlternatives.Visible = false;
        //
        // lblDisclaimer
        //
        lblDisclaimer.ForeColor = SystemColors.GrayText;
        lblDisclaimer.Location = new Point(32, 700);
        lblDisclaimer.Name = "lblDisclaimer";
        lblDisclaimer.Size = new Size(760, 36);
        lblDisclaimer.TabIndex = 15;
        //
        // btnClose
        //
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Location = new Point(840, 702);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(120, 32);
        btnClose.TabIndex = 16;
        btnClose.Text = "Close";
        //
        // ProductDetailForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(992, 752);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(flowBuy);
        Controls.Add(flowFacts);
        Controls.Add(lblHistory);
        Controls.Add(flowRange);
        Controls.Add(chart);
        Controls.Add(lblLegend);
        Controls.Add(lblOffers);
        Controls.Add(lblOffersNote);
        Controls.Add(dgvOffers);
        Controls.Add(lblAlternatives);
        Controls.Add(lblAlternativesNote);
        Controls.Add(dgvAlternatives);
        Controls.Add(lblNoAlternatives);
        Controls.Add(lblDisclaimer);
        Controls.Add(btnClose);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProductDetailForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "CatchIt - Product details";
        flowBuy.ResumeLayout(false);
        flowBuy.PerformLayout();
        flowTarget.ResumeLayout(false);
        flowTarget.PerformLayout();
        flowRange.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOffers).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvAlternatives).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolTip tips;
    private Label lblTitle;
    private Label lblSubtitle;
    private FlowLayoutPanel flowBuy;
    private Label lblWhere;
    private Label lblPrice;
    private PriceTag tagSale;
    private Label lblVerdict;
    private Label lblVerdictDetail;
    private Label lblElsewhere;
    private Label lblRule;
    private Button btnWatch;
    private Label lblTargetCaption;
    private FlowLayoutPanel flowTarget;
    private TextBox txtTarget;
    private Button btnSaveTarget;
    private Label lblWatchStatus;
    private FlowLayoutPanel flowFacts;
    private Label lblHistory;
    private FlowLayoutPanel flowRange;
    private RadioButton rbThreeMonths;
    private RadioButton rbSixMonths;
    private RadioButton rbTwelveMonths;
    private RadioButton rbAll;
    private PriceChart chart;
    private Label lblLegend;
    private Label lblOffers;
    private Label lblOffersNote;
    private DataGridView dgvOffers;
    private Label lblAlternatives;
    private Label lblAlternativesNote;
    private DataGridView dgvAlternatives;
    private Label lblNoAlternatives;
    private Label lblDisclaimer;
    private Button btnClose;
}
