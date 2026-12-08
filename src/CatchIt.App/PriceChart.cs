using System.Drawing.Drawing2D;
using System.Globalization;
using CatchIt.Core.Pricing;

namespace CatchIt.App;

/// <summary>
/// A listing's price over time as a step chart, drawn directly with GDI+ (no charting package), the same way the web
/// app draws it: a price holds until it changes, named sale periods are shaded, the 90-day average is a dashed line,
/// the lowest and highest prices are marked, today's price is a yellow dot, and hovering shows the date and price.
/// </summary>
/// <remarks>
/// Give it points with <see cref="SetData"/>. When there are too few points to chart (less than a week of
/// history, user story #7) it shows <see cref="PriceChartMath.NotEnoughHistoryMessage"/> instead. All the
/// calculations that can be tested live in <see cref="PriceChartMath"/> and <see cref="SaleEvents"/>; this class only draws.
/// </remarks>
public class PriceChart : Control
{
    private static readonly CultureInfo Us = CultureInfo.GetCultureInfo("en-US");

    // Space around the plot area, in pixels: room for the price labels on the left and the months underneath.
    private const int LeftMargin = 62, RightMargin = 18, TopMargin = 18, BottomMargin = 30;

    private IReadOnlyList<PricePoint> _points = Array.Empty<PricePoint>();
    private double? _average;
    private int _hover = -1;

    /// <summary>Creates an empty chart.</summary>
    public PriceChart()
    {
        // Double buffering stops the flicker that redrawing on every mouse move would otherwise cause.
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                 | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Paper;
        ForeColor = Theme.Ink;
        Font = Theme.Label(9f);
        AccessibleName = "Price history chart";
        AccessibleRole = AccessibleRole.Chart;
    }

    /// <summary>Whether the current points are enough to draw a chart.</summary>
    private bool HasChart => PriceChartMath.HasEnoughHistory(_points);

    /// <summary>Replaces the points being charted.</summary>
    /// <param name="points">The prices to draw, oldest first.</param>
    /// <param name="average">The 90-day average, drawn as a dashed reference line when known.</param>
    public void SetData(IReadOnlyList<PricePoint> points, double? average = null)
    {
        _points = points;
        _average = average;
        _hover = -1;
        AccessibleDescription = HasChart
            ? $"From {Display.Date(points[0].Date)} to {Display.Date(points[^1].Date)}, between {Display.Money(points.Min(p => p.Price))} and {Display.Money(points.Max(p => p.Price))}"
            : PriceChartMath.NotEnoughHistoryMessage;
        Invalidate();
    }

    /// <summary>Finds the point nearest a horizontal position, for the hover display.</summary>
    /// <param name="x">A position in the control's own coordinates.</param>
    /// <returns>The index of the nearest point, or -1 when there is no chart or the position is outside the plot.</returns>
    public int NearestIndex(int x)
    {
        if (!HasChart) return -1;
        var plot = PlotArea();
        if (x < plot.Left - 6 || x > plot.Right + 6) return -1;

        var best = 0;
        var bestDistance = double.MaxValue;
        for (var i = 0; i < _points.Count; i++)
        {
            var distance = Math.Abs(XOf(_points[i].Date, plot) - x);
            if (distance < bestDistance) { best = i; bestDistance = distance; }
        }
        return best;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var nearest = NearestIndex(e.X);
        if (nearest == _hover) return;
        _hover = nearest;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover < 0) return;
        _hover = -1;
        Invalidate();
    }

    // ---- Drawing ----

    private Rectangle PlotArea() =>
        new(LeftMargin, TopMargin, Math.Max(10, Width - LeftMargin - RightMargin), Math.Max(10, Height - TopMargin - BottomMargin));

    private float XOf(DateOnly date, Rectangle plot)
    {
        var first = _points[0].Date.DayNumber;
        var span = Math.Max(1, _points[^1].Date.DayNumber - first);
        return plot.Left + (float)Math.Clamp(date.DayNumber - first, 0, span) / span * plot.Width;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.Clear(BackColor);

        if (!HasChart)
        {
            TextRenderer.DrawText(g, PriceChartMath.NotEnoughHistoryMessage, Font, ClientRectangle, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        var plot = PlotArea();
        double min = _points.Min(p => p.Price), max = _points.Max(p => p.Price);
        if (_average is { } a) { min = Math.Min(min, a); max = Math.Max(max, a); }
        var ticks = PriceChartMath.NiceTicks(min, max);
        double axisMin = ticks[0], axisMax = ticks[^1];
        float YOf(double price) => plot.Bottom - (float)((price - axisMin) / (axisMax - axisMin)) * plot.Height;

        DrawBands(g, plot);
        DrawAxes(g, plot, ticks, YOf);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        var step = StepLine(plot, YOf);
        using (var area = new GraphicsPath())
        {
            area.AddLines(step);
            area.AddLine(step[^1], new PointF(step[^1].X, plot.Bottom));
            area.AddLine(new PointF(step[^1].X, plot.Bottom), new PointF(step[0].X, plot.Bottom));
            area.CloseFigure();
            using var fill = new SolidBrush(Color.FromArgb(13, Theme.Ink));
            g.FillPath(fill, area);
        }

        if (_average is { } avg)
        {
            var y = YOf(avg);
            using var dash = new Pen(Theme.Muted, 1.25f) { DashPattern = [4f, 3f] };
            g.DrawLine(dash, plot.Left, y, plot.Right, y);
            Note(g, $"90-day avg {Display.Money(avg)}", plot.Left + 6, y - 6, StringAlignment.Near, above: true);
        }

        using (var pen = new Pen(Theme.Ink, 2f) { LineJoin = LineJoin.Round })
            g.DrawLines(pen, step);

        // The lowest and highest price on screen (the first of equal ones), so a bargain or a peak stands out.
        var line = _points.Select(p => new PointF(XOf(p.Date, plot), YOf(p.Price))).ToArray();
        var low = IndexOf(_points, minimum: true);
        var high = IndexOf(_points, minimum: false);
        if (_points[high].Price > _points[low].Price)
        {
            Marker(g, line[high], $"High {Display.Money(_points[high].Price)}", above: true, plot);
            Marker(g, line[low], $"Low {Display.Money(_points[low].Price)}", above: false, plot);
        }

        // Today's price: a yellow dot, the tag colour.
        var now = line[^1];
        using (var tag = new SolidBrush(Theme.Tag))
            g.FillEllipse(tag, now.X - 4.5f, now.Y - 4.5f, 9, 9);
        using (var ring = new Pen(Theme.Ink, 2f))
            g.DrawEllipse(ring, now.X - 4.5f, now.Y - 4.5f, 9, 9);

        if (_hover >= 0) DrawHover(g, line[_hover], _points[_hover], plot);
    }

    /// <summary>The step path: hold each price flat until the next sample, then move straight up or down.</summary>
    private PointF[] StepLine(Rectangle plot, Func<double, float> yOf)
    {
        var points = new List<PointF> { new(XOf(_points[0].Date, plot), yOf(_points[0].Price)) };
        foreach (var p in _points.Skip(1))
        {
            var x = XOf(p.Date, plot);
            points.Add(new PointF(x, points[^1].Y));
            points.Add(new PointF(x, yOf(p.Price)));
        }
        return points.ToArray();
    }

    /// <summary>Named sale periods (Black Friday and so on) as shaded bands behind everything else.</summary>
    private void DrawBands(Graphics g, Rectangle plot)
    {
        using var band = new SolidBrush(Theme.Band);
        foreach (var (from, to, _) in SaleEvents.Bands(_points[0].Date, _points[^1].Date))
        {
            var x1 = XOf(from, plot);
            var x2 = Math.Min(plot.Right, XOf(to.AddDays(1), plot));
            g.FillRectangle(band, x1, plot.Top, Math.Max(1, x2 - x1), plot.Height);
        }
    }

    private static int IndexOf(IReadOnlyList<PricePoint> points, bool minimum)
    {
        var best = 0;
        for (var i = 1; i < points.Count; i++)
            if (minimum ? points[i].Price < points[best].Price : points[i].Price > points[best].Price) best = i;
        return best;
    }

    private void DrawAxes(Graphics g, Rectangle plot, IReadOnlyList<double> ticks, Func<double, float> yOf)
    {
        using var gridPen = new Pen(Theme.Rule);
        foreach (var tick in ticks)
        {
            var y = (int)Math.Round(yOf(tick));
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            var label = new Rectangle(0, y - 10, plot.Left - 8, 20);
            TextRenderer.DrawText(g, Display.Money(tick), Font, label, Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
        using (var axis = new Pen(Theme.Rule2))
            g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        foreach (var (date, text) in MonthTicks(_points[0].Date, _points[^1].Date))
        {
            var x = (int)Math.Round(XOf(date, plot));
            using (var tick = new Pen(Theme.Rule2))
                g.DrawLine(tick, x, plot.Bottom, x, plot.Bottom + 5);
            var size = TextRenderer.MeasureText(g, text, Font);
            var left = Math.Clamp(x - size.Width / 2, 0, Width - size.Width);
            TextRenderer.DrawText(g, text, Font, new Point(left, plot.Bottom + 8), Theme.Muted);
        }
    }

    /// <summary>The first day of each month inside the range, thinned to at most seven labels, as on the web chart.</summary>
    private static IEnumerable<(DateOnly Date, string Label)> MonthTicks(DateOnly first, DateOnly last)
    {
        var months = new List<DateOnly>();
        for (var d = new DateOnly(first.Year, first.Month, 1).AddMonths(1); d <= last; d = d.AddMonths(1))
            months.Add(d);
        var every = Math.Max(1, (int)Math.Ceiling(months.Count / 7.0));
        for (var i = 0; i < months.Count; i += every)
        {
            var d = months[i];
            // The year appears on January and on the first label, so a long range is never ambiguous.
            yield return (d, d.Month == 1 || i == 0 ? d.ToString("MMM yyyy", Us) : d.ToString("MMM", Us));
        }
    }

    private void Marker(Graphics g, PointF at, string label, bool above, Rectangle plot)
    {
        using (var fill = new SolidBrush(Theme.Paper))
            g.FillEllipse(fill, at.X - 3.5f, at.Y - 3.5f, 7, 7);
        using (var ring = new Pen(Theme.Ink, 2f))
            g.DrawEllipse(ring, at.X - 3.5f, at.Y - 3.5f, 7, 7);
        // Keep the label inside the plot: anchor it to the right near the right edge, to the left near the left edge.
        var align = at.X > plot.Right - 70 ? StringAlignment.Far : at.X < plot.Left + 70 ? StringAlignment.Near : StringAlignment.Center;
        var y = above ? Math.Max(plot.Top + 10, at.Y - 8) : Math.Min(plot.Bottom - 4, at.Y + 18);
        Note(g, label, at.X, y, align, above);
    }

    /// <summary>A small bold label with a white halo, so it stays readable over the line and the bands.</summary>
    private void Note(Graphics g, string text, float x, float baseline, StringAlignment align, bool above)
    {
        using var font = Theme.Label(9f, FontStyle.Bold);
        var size = g.MeasureString(text, font);
        var left = align switch
        {
            StringAlignment.Far => x - size.Width,
            StringAlignment.Center => x - size.Width / 2,
            _ => x,
        };
        var top = baseline - size.Height + 3;
        using var path = new GraphicsPath();
        path.AddString(text, font.FontFamily, (int)font.Style, g.DpiY * font.SizeInPoints / 72f, new PointF(left, top), StringFormat.GenericDefault);
        using (var halo = new Pen(Theme.Paper, 4f) { LineJoin = LineJoin.Round })
            g.DrawPath(halo, path);
        using var ink = new SolidBrush(Theme.Ink2);
        g.FillPath(ink, path);
    }

    private void DrawHover(Graphics g, PointF at, PricePoint point, Rectangle plot)
    {
        using (var guide = new Pen(Theme.Muted))
            g.DrawLine(guide, at.X, plot.Top, at.X, plot.Bottom);
        using (var dot = new SolidBrush(Theme.Ink))
            g.FillEllipse(dot, at.X - 5, at.Y - 5, 10, 10);
        using (var ring = new Pen(Theme.Paper, 2f))
            g.DrawEllipse(ring, at.X - 5, at.Y - 5, 10, 10);

        // A dark read-out like the web's: the price large, the date under it.
        var price = Display.Money(point.Price);
        var date = Display.Date(point.Date);
        using var big = Theme.Label(12f, FontStyle.Bold);
        var priceSize = TextRenderer.MeasureText(g, price, big);
        var dateSize = TextRenderer.MeasureText(g, date, Font);
        var box = new Rectangle((int)at.X + 12, (int)at.Y - priceSize.Height - dateSize.Height - 18,
            Math.Max(priceSize.Width, dateSize.Width) + 16, priceSize.Height + dateSize.Height + 10);
        // Keep the box on the chart: flip to the left of the point near the right edge, and below it near the top.
        if (box.Right > Width - 2) box.X = (int)at.X - 12 - box.Width;
        if (box.Top < 2) box.Y = (int)at.Y + 12;

        using (var path = Rounded(box, 4))
        using (var fill = new SolidBrush(Theme.Ink))
            g.FillPath(fill, path);
        TextRenderer.DrawText(g, price, big, new Point(box.X + 8, box.Y + 5), Theme.Paper);
        TextRenderer.DrawText(g, date, Font, new Point(box.X + 8, box.Y + 5 + priceSize.Height), Theme.Rule2);
    }

    private static GraphicsPath Rounded(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
