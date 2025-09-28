using Plot.Application.Services;
using Plot.Domain.Events;
using Plot.Infrastructure.Logging;
using Plot.Modules.Export;
using Plot.Modules.Graph;
using Plot.Modules.Input;
using Plot.Shell.Views;
using Prism.Ioc;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace Plot.Shell
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell() => Container.Resolve<MainWindow>();

        protected override void RegisterTypes(IContainerRegistry cr)
        {
            // APPLICATION services
            cr.RegisterSingleton<Plot.Application.Services.IAppState, Plot.Application.Services.AppState>();
            cr.RegisterSingleton<Plot.Application.Services.IStatePersistence, Plot.Application.Services.StatePersistence>();
            cr.RegisterSingleton<IAppLoggerFactory, AppLoggerFactory>();
            // INFRASTRUCTURE services
            cr.RegisterSingleton<Plot.Application.Services.IPluginCatalog, Plot.Infrastructure.Plugins.PluginCatalog>();
            cr.RegisterSingleton<Plot.Application.Services.IFunctionSampler, Plot.Infrastructure.Sampling.FunctionSampler>();
            cr.RegisterSingleton<Plot.Application.Services.ISvgExporter, Plot.Infrastructure.Export.SvgExporter>();
            cr.RegisterSingleton<Plot.Infrastructure.Serialization.Factory.IConfigSerializer, Plot.Infrastructure.Serialization.Xml.XmlConfigSerializer>();
            cr.RegisterSingleton<Plot.Infrastructure.Serialization.Factory.IConfigSerializerFactory, Plot.Infrastructure.Serialization.Factory.ConfigSerializerFactory>();
            cr.RegisterSingleton<Plot.Application.Services.IConfigService, Plot.Infrastructure.Config.ConfigService>();
            cr.RegisterSingleton<Plot.Infrastructure.Serialization.Factory.IConfigSerializerFactory,
                         Plot.Infrastructure.Serialization.Factory.ConfigSerializerFactory>();
            cr.RegisterSingleton<Plot.Application.Services.IConfigService,
                                 Plot.Infrastructure.Config.ConfigService>();
            

        }

        protected override void ConfigureModuleCatalog(IModuleCatalog catalog)
        {
            catalog.AddModule<InputModule>();
            catalog.AddModule<GraphModule>();
            catalog.AddModule<ExportModule>();
            catalog.AddModule<Plot.Serialization.Xml.XmlSerializationModule>();
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            var rm = Container.Resolve<IRegionManager>();
            rm.RequestNavigate("InputRegion", "InputView");
            rm.RequestNavigate("GraphRegion", "GraphView");
            rm.RequestNavigate("ExportRegion", "OutputView");

            // Defer until UI is ready
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                var cfg = await Container.Resolve<IConfigService>().LoadAsync();
                if (cfg is null) return;

                var ea = Container.Resolve<IEventAggregator>();
                // 1) push inputs into the input VM
                ea.GetEvent<ApplyInputStateEvent>().Publish(
                    new InputState(cfg.Amplitude, cfg.Phase, cfg.Frequency, cfg.XMin, cfg.XMax, cfg.PluginId));

                // 2) plot using the same single source of truth
                ea.GetEvent<PlotRequestEvent>().Publish(
                    new PlotRequest(cfg.PluginId, cfg.Amplitude, cfg.Phase, cfg.Frequency, cfg.XMin, cfg.XMax));

                // 3) restore viewport if present
                ea.GetEvent<ApplyViewportEvent>().Publish(cfg.Viewport);
            }), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            
            LoggerInitialization();
        }

        private void LoggerInitialization()
        {
            var lf = Container.Resolve<IAppLoggerFactory>();
            var log = lf.Create("Global");

            // WPF UI thread exceptions
            this.DispatcherUnhandledException += async (s, e) =>
            {
                await log.Error(e.Exception, "DispatcherUnhandledException");
                e.Handled = true; // avoid crash if you want graceful handling
            };

            // Task exceptions not observed by awaits
            TaskScheduler.UnobservedTaskException += async (s, e) =>
            {
                await log.Error(e.Exception, "UnobservedTaskException");
                e.SetObserved();
            };

            // Non-UI thread exceptions
            AppDomain.CurrentDomain.UnhandledException += async (s, e) =>
            {
                var ex = e.ExceptionObject as Exception ?? new Exception("Unknown AppDomain exception");
                await log.Error(ex, "AppDomain.CurrentDomain.UnhandledException");
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try { 
                Container.Resolve<IStatePersistence>().SaveLastSync();
                if (Container.Resolve<IAppLoggerFactory>() is IDisposable d)
                    d.Dispose();
            } catch { }
            base.OnExit(e);
        }
    }
}
