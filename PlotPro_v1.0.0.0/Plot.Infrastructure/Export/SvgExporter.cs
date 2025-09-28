using Plot.Application.Services;
using Plot.Domain.Models;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace Plot.Infrastructure.Export
{

    /// <summary>
    /// Exports plot data to an SVG file with axes, grid lines, labels, and styled series.
    /// </summary>
    public sealed class SvgExporter : ISvgExporter
    {

        /// <summary>
        /// Calculates a "nice" number for axis scaling based on the given range.
        /// </summary>
        static double NiceNum(double range, bool round)
        {
            if (range <= 0) return 1;
            double exp = Math.Floor(Math.Log10(range));
            double f = range / Math.Pow(10, exp);
            double nf = round ? (f < 1.5 ? 1 : f < 3 ? 2 : f < 7 ? 5 : 10)
                              : (f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10);
            return nf * Math.Pow(10, exp);
        }


        /// <summary>
        /// Generates a list of evenly spaced tick values for an axis.
        /// </summary>
        private static List<double> NiceTicks(double min, double max, int maxTicks)
        {
            var ticks = new List<double>();
            if (maxTicks < 2)
            {
                ticks.Add(min);
                ticks.Add(max);
                return ticks;
            }

            if (min == max)
            {
                double eps = (Math.Abs(min) < 1 ? 1 : Math.Abs(min)) * 0.01;
                min -= eps; max += eps;
            }

            double range = NiceNum(max - min, false);
            double step = NiceNum(range / (maxTicks - 1), true);
            double graphMin = Math.Floor(min / step) * step;
            double graphMax = Math.Ceiling(max / step) * step;

            // guard step
            if (step <= 0 || double.IsNaN(step) || double.IsInfinity(step))
            {
                ticks.Add(min); ticks.Add(max);
                return ticks;
            }

            for (double x = graphMin; x <= graphMax + 0.5 * step; x += step)
                ticks.Add(x);

            return ticks;

            static double NiceNum(double val, bool round)
            {
                if (val <= 0 || double.IsNaN(val) || double.IsInfinity(val)) return 1.0;
                double exp = Math.Floor(Math.Log10(val));
                double f = val / Math.Pow(10, exp);
                double nice = round
                    ? (f < 1.5 ? 1 : (f < 3 ? 2 : (f < 7 ? 5 : 10)))
                    : (f <= 1 ? 1 : (f <= 2 ? 2 : (f <= 5 ? 5 : 10)));
                return nice * Math.Pow(10, exp);
            }
        }



        /// <summary>
        /// Exports the given plot series to an SVG file with specified dimensions and labels.
        /// </summary>
        public void Export(
           string path,
           IEnumerable<PlotSeries> series,
           GraphViewport vp,
           int width,
           int height,
           string xLabel = "",
           string yLabel = "")
        {
            // --- Layout (same margins as canvas) ---
            const double L = 48, R = 16, T = 16, B = 32;
            double plotLeft = L, plotTop = T;
            double plotW = Math.Max(1, width - L - R);
            double plotH = Math.Max(1, height - T - B);
            double plotRight = plotLeft + plotW;
            double plotBottom = plotTop + plotH;

            // World → screen mapping (safe denominators)
            double wx = Math.Max(1e-12, vp.XMax - vp.XMin);
            double wy = Math.Max(1e-12, vp.YMax - vp.YMin);
            double SX(double x) => plotLeft + (x - vp.XMin) / wx * plotW;
            double SY(double y) => plotBottom - (y - vp.YMin) / wy * plotH; // SVG Y grows downwards

            // Ticks (self-contained)
            var xticks = NiceTicks(vp.XMin, vp.XMax, 10);
            var yticks = NiceTicks(vp.YMin, vp.YMax, 6);
            bool xHasZero = (vp.XMin <= 0 && 0 <= vp.XMax);
            bool yHasZero = (vp.YMin <= 0 && 0 <= vp.YMax);

            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();

            sb.AppendLine($@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{width}"" height=""{height}"" viewBox=""0 0 {width} {height}"">");
            sb.AppendLine($@"<rect width=""100%"" height=""100%"" fill=""white""/>");

            // Clip only the SERIES to the plot area
            sb.AppendLine($@"<defs><clipPath id=""plotClip""><rect x=""{plotLeft.ToString(inv)}"" y=""{plotTop.ToString(inv)}"" width=""{plotW.ToString(inv)}"" height=""{plotH.ToString(inv)}""/></clipPath></defs>");

            // --- Grid ---
            foreach (var x in xticks)
            {
                var X = SX(x).ToString(inv);
                sb.AppendLine($@"<line x1=""{X}"" y1=""{plotTop.ToString(inv)}"" x2=""{X}"" y2=""{plotBottom.ToString(inv)}"" stroke=""#E8E8E8"" stroke-width=""1""/>");
            }
            foreach (var y in yticks)
            {
                var Y = SY(y).ToString(inv);
                sb.AppendLine($@"<line x1=""{plotLeft.ToString(inv)}"" y1=""{Y}"" x2=""{plotRight.ToString(inv)}"" y2=""{Y}"" stroke=""#E8E8E8"" stroke-width=""1""/>");
            }

            // --- Zero axes ---
            if (xHasZero)
            {
                var X0 = SX(0).ToString(inv);
                sb.AppendLine($@"<line x1=""{X0}"" y1=""{plotTop.ToString(inv)}"" x2=""{X0}"" y2=""{plotBottom.ToString(inv)}"" stroke=""#808080"" stroke-width=""1.5""/>");
            }
            if (yHasZero)
            {
                var Y0 = SY(0).ToString(inv);
                sb.AppendLine($@"<line x1=""{plotLeft.ToString(inv)}"" y1=""{Y0}"" x2=""{plotRight.ToString(inv)}"" y2=""{Y0}"" stroke=""#808080"" stroke-width=""1.5""/>");
            }

            // --- SERIES (clipped to plot area) ---
            sb.AppendLine($@"<g clip-path=""url(#plotClip)"">");

            foreach (var s in series)
            {
                if (s.Points == null || s.Points.Count < 2) continue;

                string color = string.IsNullOrWhiteSpace(s.ColorHex) ? "#000000" : s.ColorHex!;
                string d = BuildPathDataDiscontinuityAware(s, SX, SY, vp, plotH);

                sb.AppendLine(
                    $@"<path d=""{d}"" fill=""none"" stroke=""{color}"" stroke-width=""{s.Thickness.ToString(inv)}"" " +
                    @"stroke-linecap=""butt"" stroke-linejoin=""miter"" vector-effect=""non-scaling-stroke""/>");
            }

            sb.AppendLine("</g>");

            // --- Tick labels inside the plot ---
            foreach (var x in xticks)
            {
                string X = SX(x).ToString(inv);
                double y = xHasZero ? SY(0) + 12 : plotBottom - 4;
                sb.AppendLine($@"<text x=""{X}"" y=""{y.ToString(inv)}"" font-family=""Segoe UI"" font-size=""11"" fill=""#666"" text-anchor=""middle"" dominant-baseline=""alphabetic"">{x.ToString("G", inv)}</text>");
            }
            foreach (var y in yticks)
            {
                string Y = SY(y).ToString(inv);
                double x = yHasZero ? SX(0) + 4 : plotLeft + 4;
                sb.AppendLine($@"<text x=""{x.ToString(inv)}"" y=""{Y}"" font-family=""Segoe UI"" font-size=""11"" fill=""#666"" text-anchor=""start"" dominant-baseline=""central"">{y.ToString("G", inv)}</text>");
            }

            // --- Axis labels (inside panel) ---
            string xLab = string.IsNullOrWhiteSpace(xLabel) ? "x" : xLabel;
            string yLab = string.IsNullOrWhiteSpace(yLabel) ? "y" : yLabel;

            sb.AppendLine(
                $@"<text x=""{(plotLeft + plotW / 2).ToString(inv)}"" y=""{(height - (B - 16) / 2).ToString(inv)}"" " +
                @"font-family=""Segoe UI"" font-size=""12"" fill=""#888"" text-anchor=""middle"" dominant-baseline=""alphabetic"">" +
                System.Security.SecurityElement.Escape(xLab) + "</text>");

            sb.AppendLine(
                $@"<g transform=""translate({(L / 2).ToString(inv)},{(plotTop + plotH / 2).ToString(inv)}) rotate(-90)"">" +
                @"<text x=""0"" y=""0"" font-family=""Segoe UI"" font-size=""12"" fill=""#888"" text-anchor=""middle"" dominant-baseline=""central"">" +
                System.Security.SecurityElement.Escape(yLab) + "</text></g>");

            sb.AppendLine("</svg>");

            // Write file
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private static string BuildPathDataDiscontinuityAware(
            PlotSeries s,
            Func<double, double> SX,
            Func<double, double> SY,
            GraphViewport vp,
            double plotH)
        {
            var inv = CultureInfo.InvariantCulture;
            var dsb = new StringBuilder();

            // thresholds like canvas
            double yRange = Math.Max(1e-12, vp.YMax - vp.YMin);
            double maxWorldJumpY = yRange * 0.50;  // break if Δy > 50% world Y range
            double maxScreenJump = plotH * 0.40;  // or ΔscreenY > 40% of plot height

            const double minPixelStep = 0.5;       // optional pixel decimation

            bool started = false;
            double prevWorldY = 0;
            double prevSX = double.NaN, prevSY = double.NaN;
            double prevSYForJump = 0;

            for (int i = 0; i < s.Points.Count; i++)
            {
                var p = s.Points[i];
                double y = p.Y;

                if (double.IsNaN(y) || double.IsInfinity(y))
                {
                    started = false;
                    continue;
                }

                double sx = SX(p.X);
                double sy = SY(y);

                // pixel decimation (skip near-duplicates)
                if (!double.IsNaN(prevSX) &&
                    Math.Abs(sx - prevSX) < minPixelStep &&
                    Math.Abs(sy - prevSY) < minPixelStep)
                {
                    continue;
                }

                if (!started)
                {
                    dsb.AppendFormat(inv, "M {0:F3} {1:F3} ", sx, sy);
                    started = true;
                    prevWorldY = y;
                    prevSYForJump = sy;
                    prevSX = sx; prevSY = sy;
                    continue;
                }

                double dyWorld = Math.Abs(y - prevWorldY);
                double dyScreen = Math.Abs(sy - prevSYForJump);

                if (dyWorld > maxWorldJumpY || dyScreen > maxScreenJump)
                {
                    dsb.AppendFormat(inv, "M {0:F3} {1:F3} ", sx, sy);  // break
                }
                else
                {
                    dsb.AppendFormat(inv, "L {0:F3} {1:F3} ", sx, sy);
                }

                prevWorldY = y;
                prevSYForJump = sy;
                prevSX = sx; prevSY = sy;
            }

            return dsb.ToString();
        }

    }
}
