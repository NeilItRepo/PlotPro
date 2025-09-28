using Plot.Application.Services;
using Plot.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotPro.Tests.Unit.Helpers
{
    internal sealed class TestConfigService : IConfigService
    {
        private readonly string _folder;
        public TestConfigService(string folder) => _folder = folder;

        public string GetConfigPath() => Path.Combine(_folder, "config.test.xml");

        public Task<PlotConfig?> LoadAsync()
        {
            var path = GetConfigPath();
            if (!File.Exists(path)) return Task.FromResult<PlotConfig?>(null);
            var xml = File.ReadAllText(path);
            return Task.FromResult(Deserialize(xml));
        }

        public Task SaveAsync(PlotConfig config)
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(GetConfigPath(), Serialize(config));
            return Task.CompletedTask;
        }

        // Optional sync used in A11
        public void SaveSync(PlotConfig config)
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(GetConfigPath(), Serialize(config));
        }

        // Simple XML (swap with your serializer if needed)
        private static string Serialize(PlotConfig c)
        {
            return
$@"<PlotConfig>
  <Amplitude>{c.Amplitude}</Amplitude>
  <Phase>{c.Phase}</Phase>
  <Frequency>{c.Frequency}</Frequency>
  <XMin>{c.XMin}</XMin>
  <XMax>{c.XMax}</XMax>
  <PluginId>{System.Security.SecurityElement.Escape(c.PluginId ?? "sin")}</PluginId>
</PlotConfig>";
        }

        private static PlotConfig Deserialize(string xml)
        {
            double GetD(string tag)
            {
                var a = $"<{tag}>"; var b = $"</{tag}>";
                var i = xml.IndexOf(a); var j = xml.IndexOf(b);
                if (i < 0 || j < 0) return 0;
                var s = xml.Substring(i + a.Length, j - (i + a.Length));
                return double.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0.0;
            }
            string GetS(string tag)
            {
                var a = $"<{tag}>"; var b = $"</{tag}>";
                var i = xml.IndexOf(a); var j = xml.IndexOf(b);
                if (i < 0 || j < 0) return "sin";
                return xml.Substring(i + a.Length, j - (i + a.Length));
            }
            return new PlotConfig
            {
                Amplitude = GetD(nameof(PlotConfig.Amplitude)),
                Phase = GetD(nameof(PlotConfig.Phase)),
                Frequency = GetD(nameof(PlotConfig.Frequency)),
                XMin = GetD(nameof(PlotConfig.XMin)),
                XMax = GetD(nameof(PlotConfig.XMax)),
                PluginId = GetS(nameof(PlotConfig.PluginId))
            };
        }
    }

    public static class TestData
    {
        public static string TempDir()
            => System.IO.Path.Combine(System.IO.Path.GetTempPath(), "PlotProTests", System.Guid.NewGuid().ToString("N"));
    }

    public readonly record struct TestViewport(double XMin, double XMax, double YMin, double YMax);

    public static class ViewportHelper
    {
        public static TestViewport AutoFit(IEnumerable<PlotSeries> series, bool symmetricAxes)
        {
            var xs = series.SelectMany(s => s.Points.Select(p => p.X)).ToList();
            var ys = series.SelectMany(s => s.Points.Select(p => p.Y)).ToList();

            if (xs.Count == 0 || ys.Count == 0)
                return new TestViewport(-1, 1, -1, 1); // sane default

            double xmin = xs.Min(), xmax = xs.Max();
            double ymin = ys.Min(), ymax = ys.Max();

            if (symmetricAxes)
            {
                var xAbs = Math.Max(Math.Abs(xmin), Math.Abs(xmax));
                var yAbs = Math.Max(Math.Abs(ymin), Math.Abs(ymax));
                xmin = -xAbs; xmax = xAbs;
                ymin = -yAbs; ymax = yAbs;
            }

            return new TestViewport(xmin, xmax, ymin, ymax);
        }
    }
}
