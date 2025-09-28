using Prism.Ioc;
using Prism.Modularity;
using System.Reflection;

namespace Plot.Modules.Export
{
    public sealed class ExportModule : IModule
    {
        public void RegisterTypes(IContainerRegistry cr)
        {
            cr.RegisterForNavigation<Views.OutputView>("OutputView");
            cr.RegisterSingleton<ViewModels.OutputViewModel>();
        }

        public void OnInitialized(Prism.Ioc.IContainerProvider container) { }
    }
}
