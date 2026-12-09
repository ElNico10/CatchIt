using System.Drawing.Drawing2D;

namespace CatchIt.App;

/// <summary>
/// The look shared by every window, matching the web app: white paper, black ink, one blue for links,
/// green and red for price down and up, and the yellow shelf-edge price tag for sales and reached targets.
/// </summary>
/// <remarks>
/// Each form calls <see cref="Apply"/> after <c>InitializeComponent</c>, so the designer files stay plain WinForms.
/// Prices and headings use Bahnschrift, the DIN-style face that ships with Windows; body text stays Segoe UI at the
/// designer's size, so nothing is rescaled. Grid cells whose text is <see cref="OnSaleText"/> or
/// <see cref="TargetReachedText"/> are drawn as tags.
/// </remarks>
internal static class Theme
{
    public static readonly Color Paper = Color.White;
    public static readonly Color Panel = ColorTranslator.FromHtml("#f5f6f8");
    public static readonly Color Panel2 = ColorTranslator.FromHtml("#eceef2");
    public static readonly Color Ink = ColorTranslator.FromHtml("#15171c");
    public static readonly Color Ink2 = ColorTranslator.FromHtml("#474d59");
    public static readonly Color Muted = ColorTranslator.FromHtml("#636a77");
    public static readonly Color Rule = ColorTranslator.FromHtml("#e2e5ea");
    public static readonly Color Rule2 = ColorTranslator.FromHtml("#c9ced6");
    public static readonly Color Link = ColorTranslator.FromHtml("#1456c9");
    public static readonly Color Tag = ColorTranslator.FromHtml("#ffd60a");
    public static readonly Color TagInk = ColorTranslator.FromHtml("#1d1800");
    public static readonly Color TagSoft = ColorTranslator.FromHtml("#fff5c2");
    public static readonly Color Down = ColorTranslator.FromHtml("#0d7a3e");
    public static readonly Color Up = ColorTranslator.FromHtml("#b3261e");
    public static readonly Color Star = ColorTranslator.FromHtml("#b87900");
    public static readonly Color Band = Color.FromArgb(44, 255, 196, 0);

    /// <summary>The grid cell text drawn as a yellow tag on the search screen.</summary>
    public const string OnSaleText = "On Sale";

    /// <summary>The grid cell text drawn as a yellow tag on the watchlist.</summary>
    public const string TargetReachedText = "Target reached";

    private const string LabelFace = "Bahnschrift";

    /// <summary>The DIN-style face used for prices, headings and tags.</summary>
    /// <param name="size">Size in points.</param>
    /// <param name="style">Bold for headings and prices.</param>
    public static Font Label(float size, FontStyle style = FontStyle.Regular) => new(LabelFace, size, style);

    /// <summary>Styles a form and everything on it. Call once, after <c>InitializeComponent</c>.</summary>
    /// <param name="form">The form to style.</param>
    public static void Apply(Form form)
    {
        form.BackColor = Paper;
        form.ForeColor = Ink;
        StyleChildren(form, form);
    }

    private static void StyleChildren(Control parent, Form form)
    {
        foreach (Control c in parent.Controls)
        {
            Style(c, form);
            if (c is not DataGridView) StyleChildren(c, form);
        }
    }

    private static void Style(Control c, Form form)
    {
        // The designer files use the stock colours; swap them for the palette here so the designers stay simple.
        c.ForeColor = Remap(c.ForeColor);
        switch (c)
        {
            case Button b:
                StyleButton(b, primary: form.AcceptButton == b);
                break;
            case LinkLabel link:
                link.LinkColor = Link;
                link.ActiveLinkColor = Link;
                link.VisitedLinkColor = Link;
                link.LinkBehavior = LinkBehavior.HoverUnderline;
                break;
            case Label label when label.Name == "lblTitle":
                // Headings in the label face, one step larger since Bahnschrift runs narrow.
                label.Font = Label(label.Font.Size + 1, FontStyle.Bold);
                break;
            case TextBox t:
                t.BorderStyle = BorderStyle.FixedSingle;
                if (t.ReadOnly) t.BackColor = Panel;
                break;
            case ComboBox combo:
                combo.FlatStyle = FlatStyle.Flat;
                break;
            case DataGridView grid:
                StyleGrid(grid);
                break;
            case GroupBox group:
                group.ForeColor = Ink2;
                break;
        }
    }

    private static Color Remap(Color c) =>
        c == Color.Firebrick ? Up
        : c == Color.ForestGreen || c == Color.SeaGreen ? Down
        : c == SystemColors.GrayText ? Muted
        : c == SystemColors.ControlText ? Ink
        : c;

    /// <summary>Flat buttons: black with white text for the main action, outlined otherwise.</summary>
    /// <param name="b">The button.</param>
    /// <param name="primary">True for the form's main action.</param>
    public static void StyleButton(ButtonBase b, bool primary)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.FlatAppearance.BorderSize = 1;
        if (primary)
        {
            b.BackColor = Ink;
            b.ForeColor = Paper;
            b.FlatAppearance.BorderColor = Ink;
            b.FlatAppearance.MouseOverBackColor = Ink2;
            b.FlatAppearance.MouseDownBackColor = Color.Black;
        }
        else
        {
            b.BackColor = Paper;
            b.ForeColor = Ink;
            b.FlatAppearance.BorderColor = Rule2;
            b.FlatAppearance.MouseOverBackColor = Panel;
            b.FlatAppearance.MouseDownBackColor = Panel2;
        }
        if (b is CheckBox or RadioButton)
            b.FlatAppearance.CheckedBackColor = Ink;
    }

    /// <summary>Tables like the web's: no cell borders, a rule under each row, quiet headers, pale yellow selection.</summary>
    /// <param name="grid">The grid to style.</param>
    public static void StyleGrid(DataGridView grid)
    {
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Paper;
        grid.GridColor = Rule;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 34;
        foreach (DataGridViewRow row in grid.Rows) row.Height = 34;

        var header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = Paper;
        header.ForeColor = Muted;
        header.SelectionBackColor = Paper;
        header.SelectionForeColor = Muted;
        header.Font = Label(9.5f, FontStyle.Bold);
        header.Padding = new Padding(6, 0, 6, 0);

        var cell = grid.DefaultCellStyle;
        cell.BackColor = Paper;
        cell.ForeColor = Ink;
        cell.SelectionBackColor = TagSoft;
        cell.SelectionForeColor = Ink;
        cell.Padding = new Padding(6, 0, 6, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Paper;

        // Column styles set in the designer (green bold for a deal, for example) keep their font but take the palette.
        foreach (DataGridViewColumn column in grid.Columns)
        {
            var s = column.DefaultCellStyle;
            s.ForeColor = Remap(s.ForeColor);
            s.SelectionBackColor = TagSoft;
            s.SelectionForeColor = s.ForeColor.IsEmpty ? Ink : s.ForeColor;
            if (s.Alignment is DataGridViewContentAlignment.MiddleRight && column.Name.Contains("Price"))
                s.Font = Label(10.5f, FontStyle.Bold);
        }

        grid.CellPainting -= PaintTagCell;
        grid.CellPainting += PaintTagCell;
    }

    /// <summary>Draws "On Sale" and "Target reached" cells as yellow tags.</summary>
    private static void PaintTagCell(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics == null || e.Value is not string text || text is not (OnSaleText or TargetReachedText))
            return;
        e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
        using var font = Label(9f, FontStyle.Bold);
        var size = TagSize(e.Graphics, text, font);
        var bounds = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + (e.CellBounds.Height - size.Height) / 2, size.Width, size.Height);
        DrawTag(e.Graphics, bounds, text, font);
        e.Handled = true;
    }

    /// <summary>The size a tag needs for this text: the notch on the left, then padding around the text.</summary>
    public static Size TagSize(Graphics g, string text, Font font)
    {
        var t = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
        var notch = t.Height * 2 / 3;
        return new Size(notch + 6 + t.Width + 9, t.Height + 10);
    }

    /// <summary>
    /// Draws the yellow shelf-edge tag: a pointed left end with a punched hole, like the paper price tags on shop shelves.
    /// </summary>
    /// <param name="g">Where to draw.</param>
    /// <param name="bounds">The tag's box, from <see cref="TagSize"/>.</param>
    /// <param name="text">The tag text.</param>
    /// <param name="font">The tag font.</param>
    public static void DrawTag(Graphics g, Rectangle bounds, string text, Font font)
    {
        var notch = (bounds.Height - 10) * 2 / 3;
        var oldMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = new GraphicsPath())
        {
            path.AddPolygon(new PointF[]
            {
                new(bounds.Left + notch, bounds.Top), new(bounds.Right, bounds.Top), new(bounds.Right, bounds.Bottom),
                new(bounds.Left + notch, bounds.Bottom), new(bounds.Left, bounds.Top + bounds.Height / 2f),
            });
            // The hole: an ellipse in the same path is left unfilled under the default alternate fill mode.
            var r = Math.Max(2f, bounds.Height / 10f);
            path.AddEllipse(bounds.Left + notch - r, bounds.Top + bounds.Height / 2f - r, 2 * r, 2 * r);
            using var brush = new SolidBrush(Tag);
            g.FillPath(brush, path);
        }
        g.SmoothingMode = oldMode;
        var textBox = new Rectangle(bounds.Left + notch + 6, bounds.Top, bounds.Width - notch - 6, bounds.Height);
        TextRenderer.DrawText(g, text, font, textBox, TagInk,
            TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }
}

/// <summary>A yellow price tag as a control, for the product window's On Sale mark.</summary>
internal sealed class PriceTag : Control
{
    /// <summary>Creates a tag; set <see cref="Control.Text"/> and <see cref="Control.Font"/>.</summary>
    public PriceTag()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                 | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        AccessibleRole = AccessibleRole.StaticText;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        using var g = CreateGraphics();
        return Theme.TagSize(g, Text, Font);
    }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Size = GetPreferredSize(Size.Empty); AccessibleName = Text; Invalidate(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Size = GetPreferredSize(Size.Empty); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e) => Theme.DrawTag(e.Graphics, ClientRectangle, Text, Font);
}
