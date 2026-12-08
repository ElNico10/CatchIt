using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using CatchIt.Core.Pricing;

namespace CatchIt.Web;

/// <summary>
/// Draws the price history as an inline SVG step chart, using the same axis maths as the desktop chart.
/// A price holds until it changes, so the line moves in steps rather than sloping between samples.
/// </summary>
/// <remarks>
/// Colours come from CSS classes (<c>chart-*</c> in site.css) so the chart follows light and dark mode.
/// The points are also written to <c>data-points</c> for the hover read-out in site.js; without script the chart still reads fine.
/// </remarks>
public static class ChartSvg
{
    private const int W = 760, H = 300, Left = 58, Right = 18, Top = 22, Bottom = 30;
    private const int PlotBottom = H - Bottom, PlotRight = W - Right;

    private static string N(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);

    /// <summary>Returns the SVG markup for the points, oldest first. The caller checks there is enough history.</summary>
    /// <param name="points">The price history to draw, oldest first, at least two points.</param>
    /// <param name="average">The 90-day average, drawn as a dashed reference line when known.</param>
    public static string Render(IReadOnlyList<PricePoint> points, double? average = null)
    {
        double min = points.Min(p => p.Price), max = points.Max(p => p.Price);
        if (average is { } a) { min = Math.Min(min, a); max = Math.Max(max, a); }
        var ticks = PriceChartMath.NiceTicks(min, max);
        double lo = ticks[0], hi = ticks[^1];
        var firstDate = points[0].Date;
        var lastDate = points[^1].Date;
        var span = Math.Max(1, lastDate.DayNumber - firstDate.DayNumber);

        double X(DateOnly d) => Left + Math.Clamp(d.DayNumber - firstDate.DayNumber, 0, span) * (PlotRight - Left) / (double)span;
        double Y(double price) => Top + (hi - price) * (PlotBottom - Top) / (hi - lo);

        var svg = new StringBuilder();
        var data = JsonSerializer.Serialize(points.Select(p => new object[] { Math.Round(X(p.Date), 1), Math.Round(Y(p.Price), 1), Format.Money(p.Price), Format.Date(p.Date) }));
        svg.Append($"<svg id=\"chart\" class=\"chart\" viewBox=\"0 0 {W} {H}\" role=\"img\" aria-label=\"Price history from {Format.Date(firstDate)} to {Format.Date(lastDate)}, between {Format.Money(points.Min(p => p.Price))} and {Format.Money(points.Max(p => p.Price))}\" data-points=\"{WebUtility.HtmlEncode(data)}\">");

        // Named sale periods (Black Friday and so on) as shaded bands behind everything else.
        foreach (var (from, to, name) in SaleBands(firstDate, lastDate))
        {
            var x1 = X(from);
            var x2 = Math.Min(PlotRight, X(to.AddDays(1)));
            svg.Append($"<rect class=\"chart-band\" x=\"{N(x1)}\" y=\"{Top}\" width=\"{N(Math.Max(1, x2 - x1))}\" height=\"{PlotBottom - Top}\"><title>{WebUtility.HtmlEncode(Cap(name))}</title></rect>");
        }

        foreach (var t in ticks)
        {
            svg.Append($"<line class=\"chart-grid\" x1=\"{Left}\" x2=\"{PlotRight}\" y1=\"{N(Y(t))}\" y2=\"{N(Y(t))}\" />");
            svg.Append($"<text class=\"chart-label\" x=\"{Left - 8}\" y=\"{N(Y(t) + 4)}\" text-anchor=\"end\">{Format.Money(t)}</text>");
        }
        foreach (var (date, label) in MonthTicks(firstDate, lastDate))
        {
            var x = X(date);
            svg.Append($"<line class=\"chart-tick\" x1=\"{N(x)}\" x2=\"{N(x)}\" y1=\"{PlotBottom}\" y2=\"{PlotBottom + 5}\" />");
            svg.Append($"<text class=\"chart-label\" x=\"{N(x)}\" y=\"{H - 8}\" text-anchor=\"middle\">{label}</text>");
        }

        // The step path: hold each price flat until the next sample, then move straight up or down.
        var step = new StringBuilder($"M{N(X(points[0].Date))} {N(Y(points[0].Price))}");
        foreach (var p in points.Skip(1))
            step.Append($" H{N(X(p.Date))} V{N(Y(p.Price))}");
        svg.Append($"<path class=\"chart-area\" d=\"{step} V{PlotBottom} H{N(X(firstDate))} Z\" />");
        svg.Append($"<line class=\"chart-axis\" x1=\"{Left}\" x2=\"{PlotRight}\" y1=\"{PlotBottom}\" y2=\"{PlotBottom}\" />");

        if (average is { } avg)
        {
            var y = Y(avg);
            svg.Append($"<line class=\"chart-avg\" x1=\"{Left}\" x2=\"{PlotRight}\" y1=\"{N(y)}\" y2=\"{N(y)}\" />");
            svg.Append($"<text class=\"chart-note\" x=\"{Left + 6}\" y=\"{N(y - 6)}\">90-day avg {Format.Money(avg)}</text>");
        }

        svg.Append($"<path class=\"chart-line\" d=\"{step}\" />");

        // Mark the lowest and highest price in view, and today's price.
        var low = points.MinBy(p => p.Price)!;
        var high = points.MaxBy(p => p.Price)!;
        if (high.Price > low.Price)
        {
            Marker(svg, X(high.Date), Y(high.Price), $"High {Format.Money(high.Price)}", above: true);
            Marker(svg, X(low.Date), Y(low.Price), $"Low {Format.Money(low.Price)}", above: false);
        }
        svg.Append($"<circle class=\"chart-now\" cx=\"{N(X(lastDate))}\" cy=\"{N(Y(points[^1].Price))}\" r=\"4.5\" />");

        // Hover read-out parts, moved by site.js.
        svg.Append($"<line class=\"chart-cursor\" x1=\"0\" x2=\"0\" y1=\"{Top}\" y2=\"{PlotBottom}\" visibility=\"hidden\" />");
        svg.Append("<circle class=\"chart-dot\" cx=\"0\" cy=\"0\" r=\"5\" visibility=\"hidden\" />");
        svg.Append("</svg>");
        return svg.ToString();
    }

    private static void Marker(StringBuilder svg, double x, double y, string label, bool above)
    {
        svg.Append($"<circle class=\"chart-mark\" cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"3.5\" />");
        // Keep the label inside the plot: anchor it to the right near the right edge, to the left near the left edge.
        var anchor = x > PlotRight - 70 ? "end" : x < Left + 70 ? "start" : "middle";
        var ty = above ? Math.Max(Top + 10, y - 9) : Math.Min(PlotBottom - 6, y + 17);
        svg.Append($"<text class=\"chart-note\" x=\"{N(x)}\" y=\"{N(ty)}\" text-anchor=\"{anchor}\">{label}</text>");
    }

    /// <summary>The runs of consecutive days inside a named sale period, clipped to the chart's dates.</summary>
    public static IEnumerable<(DateOnly From, DateOnly To, string Name)> SaleBands(DateOnly first, DateOnly last)
    {
        DateOnly? start = null;
        string? current = null;
        for (var d = first; d <= last; d = d.AddDays(1))
        {
            var name = SaleEvents.NameFor(d);
            if (name != current)
            {
                if (current != null) yield return (start!.Value, d.AddDays(-1), current);
                start = d;
                current = name;
            }
        }
        if (current != null) yield return (start!.Value, last, current);
    }

    /// <summary>The first day of each month inside the range, thinned to at most seven labels.</summary>
    private static IEnumerable<(DateOnly Date, string Label)> MonthTicks(DateOnly first, DateOnly last)
    {
        var months = new List<DateOnly>();
        for (var d = new DateOnly(first.Year, first.Month, 1).AddMonths(1); d <= last; d = d.AddMonths(1))
            months.Add(d);
        var every = (int)Math.Ceiling(months.Count / 7.0);
        var us = CultureInfo.GetCultureInfo("en-US");
        for (var i = 0; i < months.Count; i += Math.Max(1, every))
        {
            var d = months[i];
            // The year appears on January and on the first label, so a long range is never ambiguous.
            yield return (d, d.Month == 1 || i == 0 ? d.ToString("MMM yyyy", us) : d.ToString("MMM", us));
        }
    }

    private static string Cap(string s) => char.ToUpperInvariant(s[0]) + s[1..];
}
