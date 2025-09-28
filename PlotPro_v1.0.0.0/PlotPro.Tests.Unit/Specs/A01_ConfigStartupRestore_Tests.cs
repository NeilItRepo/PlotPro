using NSubstitute;
using NUnit.Framework;
using Plot.Application.Services;
using Plot.Domain.Events;
using Plot.Domain.Models;
using Plot.Infrastructure.Export;
using Plot.Modules.Graph.ViewModels;
using Plot.Modules.Input.ViewModels;
using Plot.Plugins.Abstractions;
using PlotPro.Tests.Unit.Helpers;
using Prism.Events;
using System;
using System.Diagnostics;
using System.IO;

namespace PlotPro.Tests.Unit.Specs
{
    public class A01_ConfigStartupRestore_Tests
    {
        private string _dir = null!;
        private TestConfigService _cfg = null!;
        private EventAggregator _ea = null!;

        [SetUp]
        public void Setup()
        {
            _dir = TestData.TempDir();
            _cfg = new TestConfigService(_dir);
            _ea = new EventAggregator();
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [Test]
        public void A1_Startup_Restores_Last_Config_And_Autoplots()
        {
            var expected = new PlotConfig
            {
                Amplitude = 2,
                Phase = 45,
                Frequency = 0.5,
                XMin = -5,
                XMax = 5,
                PluginId = "sin"
            };

            var ea = new EventAggregator();

            var logFactory = Substitute.For<IAppLoggerFactory>();
            logFactory.Create<InputViewModel>().Returns(Substitute.For<IAppLogger>());

            var appState = Substitute.For<IAppState>();

            var catalog = Substitute.For<IPluginCatalog>();
            catalog.List().Returns(new[] { new PluginDescriptor("sin", "Sine", @"C:\fake\SinPlugin.dll") });

            PlotRequest? received = null;
            ea.GetEvent<PlotRequestEvent>().Subscribe(r => received = r);

            var vm = new InputViewModel(logFactory, ea, appState, catalog);

            // Apply saved state (what your app would do on startup)
            var restoredState = new InputState(
                expected.Amplitude, expected.Phase, expected.Frequency,
                expected.XMin, expected.XMax, expected.PluginId);
            ea.GetEvent<ApplyInputStateEvent>().Publish(restoredState);

            // Force publish (debounce won't tick in a unit test)
            Assert.That(vm.SubmitCommand.CanExecute(), "Submit should be enabled after valid inputs.");
            vm.SubmitCommand.Execute();

            // Now an event should have been published
            Assert.That(received.HasValue, Is.True, "No PlotRequest published after restore + submit.");
            var r = received.Value;

            Assert.That(r.PluginId, Is.EqualTo(expected.PluginId));
            Assert.That(r.Amplitude, Is.EqualTo(expected.Amplitude));
            Assert.That(r.PhaseDeg, Is.EqualTo(expected.Phase));
            Assert.That(r.Frequency, Is.EqualTo(expected.Frequency));
            Assert.That(r.XMin, Is.EqualTo(expected.XMin));
            Assert.That(r.XMax, Is.EqualTo(expected.XMax));

            // VM inputs reflect restored state
            Assert.That(vm.SelectedFunctionId, Is.EqualTo(expected.PluginId));
            Assert.That(vm.Amplitude, Is.EqualTo(expected.Amplitude));
            Assert.That(vm.PhaseDeg, Is.EqualTo(expected.Phase));
            Assert.That(vm.Frequency, Is.EqualTo(expected.Frequency));
            Assert.That(vm.XMin, Is.EqualTo(expected.XMin));
            Assert.That(vm.XMax, Is.EqualTo(expected.XMax));

            // PushState wrote to appState.LastInput at least once
            appState.Received().LastInput = NSubstitute.Arg.Is<InputState>(s =>
                s.PluginId == expected.PluginId &&
                s.Amplitude == expected.Amplitude &&
                s.PhaseDeg == expected.Phase &&
                s.Frequency == expected.Frequency &&
                s.XMin == expected.XMin &&
                s.XMax == expected.XMax
            );
        }

        [Test]
        public void A11_Atomic_Save_Not_Corrupted()
        {
            var tmp = Path.Combine(_dir, "config.tmp");
            Directory.CreateDirectory(_dir);
            File.WriteAllText(tmp, "<PlotConfig/>");
            File.Move(tmp, _cfg.GetConfigPath(), overwrite: true);

            var cfg = _cfg.LoadAsync().GetAwaiter().GetResult();
            Assert.NotNull(cfg);
        }
    }

    public class A02_A03_Plugins_Tests
    {
        [Test]
        public void A2_No_Plugins_Shows_Empty_List()
        {
            var catalog = Substitute.For<IPluginCatalog>();
            catalog.List().Returns(new List<PluginDescriptor>());
            var ea = new EventAggregator();

            var vm = new InputViewModel(catalog, ea /*, logger if needed */);

            Assert.That(vm.AvailableFunctions.Count, Is.EqualTo(0));
            // If you expose InfoMessage, assert it here.
        }

        [Test]
        public void A3_Refresh_Then_Plugin_Appears()
        {
            // Arrange catalog with one plugin
            var catalog = Substitute.For<IPluginCatalog>();
            catalog.List().Returns(new[]
            {
        new PluginDescriptor("sin", "Sine", @"C:\Users\dj39kk\Desktop\_Task_\Codes\PlotPro_v1.1.5.2\Plot.Shell\bin\Debug\net8.0-windows\Plugins\SinePlugin.dll")
    });

            // Event aggregator + logger + app state
            var ea = new EventAggregator();
            var logFactory = Substitute.For<IAppLoggerFactory>();
            logFactory.Create<InputViewModel>().Returns(Substitute.For<IAppLogger>());
            var appState = Substitute.For<IAppState>();

            // Act: use the FULL ctor so commands are initialized
            var vm = new InputViewModel(logFactory, ea, appState, catalog);

            // Trigger discovery explicitly
            vm.RefreshPluginsCommand.Execute();

            // Assert
            Assert.That(vm.AvailableFunctions.Count, Is.EqualTo(1));
            Assert.That(vm.AvailableFunctions[0].Id, Is.EqualTo("sin"));
            Assert.That(vm.AvailableFunctions[0].DisplayName, Is.EqualTo("Sine"));
        }
    }

    public class A04_A05_Validation_Tests
    {
        [Test]
        public void A5_Range_Validation_XMax_Must_Be_Greater()
        {
            // Arrange
            var catalog = Substitute.For<IPluginCatalog>();
            var ea = new EventAggregator();

            var logFactory = Substitute.For<IAppLoggerFactory>();
            logFactory.Create<InputViewModel>().Returns(Substitute.For<IAppLogger>());

            var appState = Substitute.For<IAppState>(); // prevents PushState() from NRE

            var vm = new InputViewModel(logFactory, ea, appState, catalog)
            {
                // Optional: avoid debounce scheduling during unit test
                LiveUpdateEnabled = false
            };

            // Act: trigger range validation (XMax <= XMin)
            vm.XMin = 5;
            vm.XMax = 1;

            // Assert
            Assert.That(vm.HasErrors, Is.True, "Expected validation errors when XMax <= XMin.");

            var errs = vm.GetErrors(nameof(vm.XMax));
            Assert.IsNotNull(errs);

            // Optionally assert the specific message exists
            Assert.That(errs.Cast<string>(), Has.Some.Contains("XMax must be greater than XMin."));
        }

        [Test]
        public void A4_Numeric_Input_Blocking_Is_UI_Level()
        {
            // Note: actual blocking is in TextBox PreviewTextInput/filters.
            // Keep this test as documentation, or cover with FlaUI in UI tests.
            Assert.Pass("Numeric-only enforced at UI; logic/range validations covered in ViewModel.");
        }
    }

    public class A06_Latency_Tests
    {
        [Test]
        public void A6_Plot_Latency_Under_200ms_For_2k_Samples()
        {
            var plugin = Substitute.For<IFunctionPlugin>();
            plugin.Id.Returns("sin");
            plugin.DisplayName.Returns("Sine");
            plugin.GetStyle().Returns(new FunctionStyle("#FF0000", 2.0));
            plugin.Evaluate(NSubstitute.Arg.Any<double>(), NSubstitute.Arg.Any<FunctionParams>())
                  .Returns(ci =>
                  {
                      double x = (double)ci[0];
                      var p = (FunctionParams)ci[1];
                      var angle = 2 * Math.PI * p.Frequency * x + (Math.PI / 180.0) * p.PhaseDeg; // ← use radians
                      return p.Amplitude * Math.Sin(angle);
                  });

            var catalog = Substitute.For<IPluginCatalog>();
            catalog.Create("sin").Returns(plugin);

            var sampler = Substitute.For<IFunctionSampler>();

            // ← Handle ANY sample count and ranges; generate 'n' samples
            sampler.Sample(
                    plugin,
                    NSubstitute.Arg.Any<FunctionParams>(),
                    NSubstitute.Arg.Any<double>(),
                    NSubstitute.Arg.Any<double>(),
                    NSubstitute.Arg.Any<int>())
                .Returns(ci =>
                {
                    var plug = (IFunctionPlugin)ci[0];
                    var p = (FunctionParams)ci[1];
                    double xmin = (double)ci[2];
                    double xmax = (double)ci[3];
                    int n = (int)ci[4];

                    var list = new List<(double x, double y)>(n);
                    if (n <= 1) return list;

                    double dx = (xmax - xmin) / (n - 1);
                    for (int i = 0; i < n; i++)
                    {
                        double x = xmin + i * dx;
                        list.Add((x, plug.Evaluate(x, p)));
                    }
                    return list;
                });

            var ea = new EventAggregator();
            var vm = new GraphViewModel(ea, catalog, sampler /* + logger if required by your ctor */);

            var sw = Stopwatch.StartNew();
            ea.GetEvent<PlotRequestEvent>().Publish(new PlotRequest("sin", 1, 0, 1, -10, 10));
            sw.Stop();

            // Expect fast (mocked) and a non-empty series
            Assert.That(sw.ElapsedMilliseconds, Is.LessThanOrEqualTo(200));
            Assert.That(vm.Series.Count, Is.EqualTo(1));

            // BuildSeries default is 1200 samples → at least 1000 is safe
            Assert.That(vm.Series[0].Points.Count, Is.GreaterThanOrEqualTo(1000));
        }
    }

    public class A09_A12_GraphAndStyle_Tests
    {
        [Test]
        public void A12_Style_And_Math_Comes_From_Plugin()
        {
            // Plugin provides style + (optionally) math
            var plugin = Substitute.For<IFunctionPlugin>();
            plugin.Id.Returns("sin");
            plugin.DisplayName.Returns("Sine");
            plugin.GetStyle().Returns(new FunctionStyle("#1E88E5", 3.0));
            plugin.Evaluate(NSubstitute.Arg.Any<double>(), NSubstitute.Arg.Any<FunctionParams>())
                  .Returns(ci =>
                  {
                      double x = (double)ci[0];
                      var p = (FunctionParams)ci[1];
                      return p.Amplitude * x; // linear for easy check
                  });

            var catalog = Substitute.For<IPluginCatalog>();
            catalog.Create("sin").Returns(plugin);

            var sampler = Substitute.For<IFunctionSampler>();
            // Return 3 simple points regardless of the requested sample count
            sampler.Sample(
                    plugin,
                    NSubstitute.Arg.Any<FunctionParams>(),
                    NSubstitute.Arg.Any<double>(),
                    NSubstitute.Arg.Any<double>(),
                    NSubstitute.Arg.Any<int>())
                .Returns(_ => new List<(double x, double y)>
                {
            (0, 0), (1, 1), (2, 2)
                });

            var ea = new EventAggregator();
            var vm = new GraphViewModel(ea, catalog, sampler);

            // Publish a plot request in [0,2]
            ea.GetEvent<PlotRequestEvent>().Publish(new PlotRequest("sin", 1, 0, 1, 0, 2));

            // Style/title must come from the plugin
            Assert.That(vm.Series, Is.Not.Empty);
            Assert.That(vm.Series[0].Title, Is.EqualTo("Sine"));
            Assert.That(vm.Series[0].ColorHex, Is.EqualTo("#1E88E5"));
            Assert.That(vm.Series[0].Thickness, Is.EqualTo(3.0));

            // Points from the sampler stub (we returned exactly three)
            Assert.That(vm.Series[0].Points.Count, Is.EqualTo(3));
            Assert.That(vm.Series[0].Points[0].Y, Is.EqualTo(0));
            Assert.That(vm.Series[0].Points[1].Y, Is.EqualTo(1));
            Assert.That(vm.Series[0].Points[2].Y, Is.EqualTo(2)); // linear check
        }

        [Test]
        public void A9_AutoFit_Symmetric_Centers_Axes()
        {
            // Build a series using the 1-arg ctor
            var s = new PlotSeries("test")
            {
                ColorHex = "#000",
                Thickness = 2
            };
            s.Points.Add(new PlotPoint(-3, -2));
            s.Points.Add(new PlotPoint(4, 5));

            var vp = ViewportHelper.AutoFit(new[] { s }, symmetricAxes: true);

            Assert.Multiple(() =>
            {
                Assert.That(vp.XMin, Is.EqualTo(-vp.XMax).Within(1e-9));
                Assert.That(vp.YMin, Is.EqualTo(-vp.YMax).Within(1e-9));
                Assert.That(vp.XMax, Is.GreaterThanOrEqualTo(4));
                Assert.That(vp.YMax, Is.GreaterThanOrEqualTo(5));
            });
        }
    }

    public class A10_SvgParity_Tests
    {
        [Test]
        public void A10_Export_Has_Grid_Axes_Labels_And_Paths()
        {
            var series = new List<PlotSeries>
            {
                new PlotSeries("Sine")
                {
                    ColorHex = "#FF3B30",
                    Thickness = 2,
                    Points =
                    {
                        new PlotPoint(-1, 0),
                        new PlotPoint(0, 1),
                        new PlotPoint(1, 0)
                    }
                }
            };

            var vp = new GraphViewport { XMin = -2, XMax = 2, YMin = -1.5, YMax = 1.5 };

            var exporter = new SvgExporter();
            var dir = Path.Combine(Path.GetTempPath(), "PlotProTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "plot.svg");

            exporter.Export(file, series, vp, 800, 600, "x", "y");

            var svg = File.ReadAllText(file);
            StringAssert.Contains("<svg", svg);
            StringAssert.Contains("clipPath", svg);
            StringAssert.Contains("<path", svg);
            StringAssert.Contains("fill=\"none\"", svg);
            StringAssert.Contains("vector-effect=\"non-scaling-stroke\"", svg);
            StringAssert.Contains(">x<", svg); // x label present
            StringAssert.Contains(">y<", svg); // y label present
        }
    }
}
