using Plot.Domain.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using D = Plot.Domain.Models; // alias to Domain

namespace Plot.Modules.Graph.Controls
{
    public sealed class PlotSurface : FrameworkElement
    {
        // DP: Series
        public static readonly DependencyProperty SeriesProperty =
        DependencyProperty.Register(nameof(Series),
        typeof(ObservableCollection<D.PlotSeries>),
        typeof(PlotSurface),
        new FrameworkPropertyMetadata(new ObservableCollection<D.PlotSeries>(),
            FrameworkPropertyMetadataOptions.AffectsRender, OnSeriesChanged));

        public ObservableCollection<PlotSeries> Series
        {
            get => (ObservableCollection<PlotSeries>)GetValue(SeriesProperty);
            set => SetValue(SeriesProperty, value);
        }

        public static readonly DependencyProperty XLabelProperty =
            DependencyProperty.Register(nameof(XLabel), typeof(string), typeof(PlotSurface), new FrameworkPropertyMetadata("x", FrameworkPropertyMetadataOptions.AffectsRender));
        public string XLabel { get => (string)GetValue(XLabelProperty); set => SetValue(XLabelProperty, value); }

        public static readonly DependencyProperty YLabelProperty =
            DependencyProperty.Register(nameof(YLabel), typeof(string), typeof(PlotSurface), new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.AffectsRender));
        public string YLabel { get => (string)GetValue(YLabelProperty); set => SetValue(YLabelProperty, value); }

        public bool AutoFitOnSeriesChange { get; set; } = true;
        public bool SymmetricAxes { get; set; } = true;

        private static void OnSeriesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ps = (PlotSurface)d;
            if (e.OldValue is ObservableCollection<PlotSeries> old)
                old.CollectionChanged -= ps.SeriesChanged;
            if (e.NewValue is ObservableCollection<PlotSeries> neu)
                neu.CollectionChanged += ps.SeriesChanged;

            if (ps.AutoFitOnSeriesChange) ps.AutoFit();
            ps.InvalidateVisual();
        }

        private void SeriesChanged(object? s, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (AutoFitOnSeriesChange) AutoFit();
            InvalidateVisual();
        }

        // world rect
        private double _xmin = -10, _xmax = 10, _ymin = -1, _ymax = 1;

        public void SetViewport(double xmin, double xmax, double ymin, double ymax)
        {
            _xmin = xmin; _xmax = xmax; _ymin = ymin; _ymax = ymax;
            InvalidateVisual();
        }

        private void AutoFit()
        {
            var pts = Series?.SelectMany(s => s.Points) ?? Enumerable.Empty<PlotPoint>();
            if (!pts.Any()) { _xmin = -10; _xmax = 10; _ymin = -1; _ymax = 1; return; }
            _xmin = pts.Min(p => p.X); _xmax = pts.Max(p => p.X);
            _ymin = pts.Min(p => p.Y); _ymax = pts.Max(p => p.Y);
            if (SymmetricAxes)
            {
                var cx = (_xmin + _xmax) / 2; var rx = Math.Max(Math.Abs(_xmax - cx), Math.Abs(_xmin - cx));
                var cy = (_ymin + _ymax) / 2; var ry = Math.Max(Math.Abs(_ymax - cy), Math.Abs(_ymin - cy));
                _xmin = cx - rx; _xmax = cx + rx; _ymin = cy - ry; _ymax = cy + ry;
            }
        }

        private Point _last;
        private bool _panning;

        private bool _showCoord;
        private Point _coordWorld;

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            Focus(); CaptureMouse(); _panning = true; _last = e.GetPosition(this);

            // record world coordinate and show overlay
            var w = PointToWorld(_last);
            _coordWorld = w; _showCoord = true; InvalidateVisual();

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            _panning = false; ReleaseMouseCapture();
            _showCoord = false; InvalidateVisual();  // hide overlay
            base.OnMouseUp(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_panning)
            {
                var p = e.GetPosition(this);
                var dx = p.X - _last.X;
                var dy = p.Y - _last.Y;
                _last = p;

                var wx = dx * (_xmax - _xmin) / Math.Max(1.0, ActualWidth);
                var wy = dy * (_ymax - _ymin) / Math.Max(1.0, ActualHeight);
                _xmin -= wx; _xmax -= wx; _ymin += wy; _ymax += wy;
                InvalidateVisual();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            double z = e.Delta > 0 ? 0.9 : 1.1;
            var m = PointToWorld(e.GetPosition(this));
            _xmin = m.X + (_xmin - m.X) * z;
            _xmax = m.X + (_xmax - m.X) * z;
            _ymin = m.Y + (_ymin - m.Y) * z;
            _ymax = m.Y + (_ymax - m.Y) * z;
            InvalidateVisual();
            base.OnMouseWheel(e);
        }

        private Point PointToWorld(Point v)
        {
            double x = _xmin + v.X / Math.Max(1.0, ActualWidth) * (_xmax - _xmin);
            double y = _ymax - v.Y / Math.Max(1.0, ActualHeight) * (_ymax - _ymin);
            return new Point(x, y);
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            var r = new Rect(0, 0, ActualWidth, ActualHeight);
            if (r.Width <= 0 || r.Height <= 0) return;

            // internal margins to keep numbers INSIDE the panel
            const double L = 48, R = 16, T = 16, B = 32;
            var plot = new Rect(r.Left + L, r.Top + T, Math.Max(1, r.Width - L - R), Math.Max(1, r.Height - T - B));

            // safe denominators
            double wx = Math.Max(1e-12, _xmax - _xmin);
            double wy = Math.Max(1e-12, _ymax - _ymin);

            // world -> view inside 'plot'
            double VX(double x) => plot.Left + (x - _xmin) / wx * plot.Width;
            double VY(double y) => plot.Bottom - (y - _ymin) / wy * plot.Height;

            // background
            dc.DrawRectangle(Brushes.White, null, r);

            // clip ALL drawing to panel bounds (everything stays inside)
            dc.PushClip(new RectangleGeometry(r));

            // grid ticks
            var xticks = NiceTicks(_xmin, _xmax, 10);
            var yticks = NiceTicks(_ymin, _ymax, 6);

            // grid
            var penGrid = new Pen(new SolidColorBrush(Color.FromRgb(232, 232, 232)), 1);
            penGrid.Freeze();
            foreach (var x in xticks)
            {
                var vx = VX(x);
                dc.DrawLine(penGrid, new Point(vx, plot.Top), new Point(vx, plot.Bottom));
            }
            foreach (var y in yticks)
            {
                var vy = VY(y);
                dc.DrawLine(penGrid, new Point(plot.Left, vy), new Point(plot.Right, vy));
            }

            // zero axes if visible
            var penAxis = new Pen(Brushes.Gray, 1.5);
            if (_xmin <= 0 && 0 <= _xmax) dc.DrawLine(penAxis, new Point(VX(0), plot.Top), new Point(VX(0), plot.Bottom));
            if (_ymin <= 0 && 0 <= _ymax) dc.DrawLine(penAxis, new Point(plot.Left, VY(0)), new Point(plot.Right, VY(0)));

            // series (clipped to 'plot') — with discontinuity / jump breaking
            dc.PushClip(new RectangleGeometry(plot));
            if (Series is not null)
            {
                foreach (var s in Series)
                {
                    if (s.Points.Count < 2) continue;

                    var pen = new Pen(HexToBrush(s.ColorHex), s.Thickness);

                    Point? prev = null;
                    double prevWorldY = 0;
                    bool havePrevWorld = false;

                    double yRange = Math.Max(1e-12, _ymax - _ymin);
                    double maxWorldJumpY = yRange * 0.50;       // break when Δy > 50% of axis range
                    double maxScreenJump = plot.Height * 0.40;  // or jump > 40% of panel height

                    for (int i = 0; i < s.Points.Count; i++)
                    {
                        var pt = s.Points[i];
                        double y = pt.Y;

                        // treat NaN/Infinity as a break
#if NET8_0_OR_GREATER
                        if (!double.IsFinite(y))
#else
                if (double.IsNaN(y) || double.IsInfinity(y))
#endif
                        {
                            prev = null;
                            havePrevWorld = false;
                            continue;
                        }

                        var v = new Point(VX(pt.X), VY(pt.Y));

                        if (prev is Point pp && havePrevWorld)
                        {
                            // world jump
                            double dyWorld = Math.Abs(y - prevWorldY);
                            // screen jump
                            double dyScreen = Math.Abs(v.Y - pp.Y);

                            if (dyWorld > maxWorldJumpY || dyScreen > maxScreenJump)
                            {
                                prev = null;            // break segment
                                havePrevWorld = false;
                                continue;
                            }

                            dc.DrawLine(pen, pp, v);
                        }

                        prev = v;
                        prevWorldY = y;
                        havePrevWorld = true;
                    }
                }
            }
            dc.Pop(); // plot clip

            // tick numbers (INSIDE edges, or along zero-axis if present)
            var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var type = new Typeface("Segoe UI");
            bool xHasZero = (_ymin <= 0 && 0 <= _ymax);
            bool yHasZero = (_xmin <= 0 && 0 <= _xmax);

            foreach (var x in xticks)
            {
                var vx = VX(x);
                var text = new FormattedText(x.ToString("G"), System.Globalization.CultureInfo.CurrentCulture,
                                             FlowDirection.LeftToRight, type, 11, Brushes.DimGray, dpi);
                double y = xHasZero ? VY(0) + 4 : plot.Bottom - text.Height - 2;
                // keep fully inside plot
                var px = Math.Clamp(vx - text.Width / 2, plot.Left + 1, plot.Right - text.Width - 1);
                var py = Math.Clamp(y, plot.Top + 1, plot.Bottom - text.Height - 1);
                dc.DrawText(text, new Point(px, py));
            }

            foreach (var y in yticks)
            {
                var vy = VY(y);
                var text = new FormattedText(y.ToString("G"), System.Globalization.CultureInfo.CurrentCulture,
                                             FlowDirection.LeftToRight, type, 11, Brushes.DimGray, dpi);
                double x = yHasZero ? VX(0) + 4 : plot.Left + 2;
                var px = Math.Clamp(x, plot.Left + 2, plot.Right - text.Width - 2);
                var py = Math.Clamp(vy - text.Height / 2, plot.Top + 1, plot.Bottom - text.Height - 1);
                dc.DrawText(text, new Point(px, py));
            }

            // axis labels (inside panel)
            var ftX = new FormattedText(XLabel ?? "x", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, type, 12, Brushes.Gray, dpi);
            dc.DrawText(ftX, new Point(plot.Left + plot.Width / 2 - ftX.Width / 2, r.Bottom - B + (B - ftX.Height) / 2));

            var ftY = new FormattedText(YLabel ?? "y", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, type, 12, Brushes.Gray, dpi);
            dc.PushTransform(new RotateTransform(-90, r.Left + (L / 2), plot.Top + plot.Height / 2));
            dc.DrawText(ftY, new Point(r.Left + (L / 2) - ftY.Width / 2, plot.Top + plot.Height / 2 - ftY.Height / 2));
            dc.Pop();

            // coordinate overlay (_showCoord/_coordWorld assumed existing)
            if (_showCoord)
            {
                const int pad = 6;
                string text = $"x: {_coordWorld.X:F3}, y: {_coordWorld.Y:F3}";
                var ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, new Typeface("Consolas"), 12, Brushes.Black, dpi);
                var box = new Rect(new Point(plot.Left + 8, plot.Top + 8), new Size(ft.Width + 2 * pad, ft.Height + 2 * pad));
                var bg = new SolidColorBrush(Color.FromArgb(180, 255, 255, 200));
                var border = new Pen(Brushes.Goldenrod, 1);
                dc.DrawRectangle(bg, border, box);
                dc.DrawText(ft, new Point(box.X + pad, box.Y + pad));
            }

            dc.Pop(); // panel clip
        }

        //protected override void OnRender(DrawingContext dc)
        //{
        //    base.OnRender(dc);

        //    var r = new Rect(0, 0, ActualWidth, ActualHeight);
        //    if (r.Width <= 0 || r.Height <= 0) return;

        //    // internal margins to keep numbers INSIDE the panel
        //    const double L = 48, R = 16, T = 16, B = 32;
        //    var plot = new Rect(r.Left + L, r.Top + T, Math.Max(1, r.Width - L - R), Math.Max(1, r.Height - T - B));

        //    // safe denominators
        //    double wx = Math.Max(1e-12, _xmax - _xmin);
        //    double wy = Math.Max(1e-12, _ymax - _ymin);

        //    // world -> view inside 'plot'
        //    double VX(double x) => plot.Left + (x - _xmin) / wx * plot.Width;
        //    double VY(double y) => plot.Bottom - (y - _ymin) / wy * plot.Height;

        //    // background
        //    dc.DrawRectangle(Brushes.White, null, r);

        //    // clip ALL drawing to panel bounds (everything stays inside)
        //    dc.PushClip(new RectangleGeometry(r));

        //    // grid ticks
        //    var xticks = NiceTicks(_xmin, _xmax, 10);
        //    var yticks = NiceTicks(_ymin, _ymax, 6);

        //    // grid
        //    var penGrid = new Pen(new SolidColorBrush(Color.FromRgb(232, 232, 232)), 1);
        //    penGrid.Freeze();
        //    foreach (var x in xticks)
        //    {
        //        var vx = VX(x);
        //        dc.DrawLine(penGrid, new Point(vx, plot.Top), new Point(vx, plot.Bottom));
        //    }
        //    foreach (var y in yticks)
        //    {
        //        var vy = VY(y);
        //        dc.DrawLine(penGrid, new Point(plot.Left, vy), new Point(plot.Right, vy));
        //    }

        //    // zero axes if visible
        //    var penAxis = new Pen(Brushes.Gray, 1.5);
        //    if (_xmin <= 0 && 0 <= _xmax) dc.DrawLine(penAxis, new Point(VX(0), plot.Top), new Point(VX(0), plot.Bottom));
        //    if (_ymin <= 0 && 0 <= _ymax) dc.DrawLine(penAxis, new Point(plot.Left, VY(0)), new Point(plot.Right, VY(0)));

        //    // series (clipped to 'plot')
        //    dc.PushClip(new RectangleGeometry(plot));
        //    if (Series is not null)
        //    {
        //        foreach (var s in Series)
        //        {
        //            if (s.Points.Count < 2) continue;
        //            var brush = HexToBrush(s.ColorHex);
        //            var pen = new Pen(brush, s.Thickness);
        //            Point? prev = null;
        //            foreach (var p in s.Points)
        //            {
        //                var v = new Point(VX(p.X), VY(p.Y));
        //                if (prev is Point pp) dc.DrawLine(pen, pp, v);
        //                prev = v;
        //            }
        //        }
        //    }
        //    dc.Pop(); // plot clip

        //    // tick numbers (INSIDE edges, or along zero-axis if present)
        //    var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        //    var type = new Typeface("Segoe UI");
        //    bool xHasZero = (_ymin <= 0 && 0 <= _ymax);
        //    bool yHasZero = (_xmin <= 0 && 0 <= _xmax);

        //    foreach (var x in xticks)
        //    {
        //        var vx = VX(x);
        //        var text = new FormattedText(x.ToString("G"), System.Globalization.CultureInfo.CurrentCulture,
        //                                     FlowDirection.LeftToRight, type, 11, Brushes.DimGray, dpi);
        //        double y = xHasZero ? VY(0) + 4 : plot.Bottom - text.Height - 2;
        //        // keep fully inside plot
        //        var px = Math.Clamp(vx - text.Width / 2, plot.Left + 1, plot.Right - text.Width - 1);
        //        var py = Math.Clamp(y, plot.Top + 1, plot.Bottom - text.Height - 1);
        //        dc.DrawText(text, new Point(px, py));
        //    }

        //    foreach (var y in yticks)
        //    {
        //        var vy = VY(y);
        //        var text = new FormattedText(y.ToString("G"), System.Globalization.CultureInfo.CurrentCulture,
        //                                     FlowDirection.LeftToRight, type, 11, Brushes.DimGray, dpi);
        //        double x = yHasZero ? VX(0) + 4 : plot.Left + 2;
        //        var px = Math.Clamp(x, plot.Left + 2, plot.Right - text.Width - 2);
        //        var py = Math.Clamp(vy - text.Height / 2, plot.Top + 1, plot.Bottom - text.Height - 1);
        //        dc.DrawText(text, new Point(px, py));
        //    }

        //    // axis labels (inside panel)
        //    var ftX = new FormattedText(XLabel ?? "x", System.Globalization.CultureInfo.CurrentCulture,
        //        FlowDirection.LeftToRight, type, 12, Brushes.Gray, dpi);
        //    dc.DrawText(ftX, new Point(plot.Left + plot.Width / 2 - ftX.Width / 2, r.Bottom - B + (B - ftX.Height) / 2));

        //    var ftY = new FormattedText(YLabel ?? "y", System.Globalization.CultureInfo.CurrentCulture,
        //        FlowDirection.LeftToRight, type, 12, Brushes.Gray, dpi);
        //    dc.PushTransform(new RotateTransform(-90, r.Left + (L / 2), plot.Top + plot.Height / 2));
        //    dc.DrawText(ftY, new Point(r.Left + (L / 2) - ftY.Width / 2, plot.Top + plot.Height / 2 - ftY.Height / 2));
        //    dc.Pop();

        //    // coordinate overlay you already had (_showCoord/_coordWorld)
        //    if (_showCoord)
        //    {
        //        const int pad = 6;
        //        string text = $"x: {_coordWorld.X:F3}, y: {_coordWorld.Y:F3}";
        //        var ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture,
        //            FlowDirection.LeftToRight, new Typeface("Consolas"), 12, Brushes.Black, dpi);
        //        var box = new Rect(new Point(plot.Left + 8, plot.Top + 8), new Size(ft.Width + 2 * pad, ft.Height + 2 * pad));
        //        var bg = new SolidColorBrush(Color.FromArgb(180, 255, 255, 200));
        //        var border = new Pen(Brushes.Goldenrod, 1);
        //        dc.DrawRectangle(bg, border, box);
        //        dc.DrawText(ft, new Point(box.X + pad, box.Y + pad));
        //    }

        //    dc.Pop(); // panel clip
        //}

        private static Brush HexToBrush(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return Brushes.Black;
            try { return (Brush)new BrushConverter().ConvertFromString(hex ?? "#000000")!; }
            catch { return Brushes.Black; }
        }
        private static double NiceNum(double range, bool round)
        {
            if (range <= 0) return 1;
            double exp = Math.Floor(Math.Log10(range));
            double f = range / Math.Pow(10, exp);
            double nf = round
                ? (f < 1.5 ? 1 : f < 3 ? 2 : f < 7 ? 5 : 10)
                : (f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10);
            return nf * Math.Pow(10, exp);
        }
        private static List<double> NiceTicks(double min, double max, int target)
        {
            if (max <= min) { var t = min; min = max; max = t; }
            var range = NiceNum(max - min, false);
            var step = NiceNum(range / Math.Max(2, target - 1), true);
            var lo = Math.Floor(min / step) * step;
            var hi = Math.Ceiling(max / step) * step;
            var ticks = new List<double>();
            for (double v = lo; v <= hi + step * 0.5; v += step)
                ticks.Add(Math.Round(v, 10));
            return ticks;
        }
    }
}
