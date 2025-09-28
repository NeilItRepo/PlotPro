using Prism.Ioc;
using Prism.Modularity;

namespace Plot.Modules.Input
{
    public sealed class InputModule : IModule
    {
        public void RegisterTypes(IContainerRegistry cr)
        {
            cr.RegisterForNavigation<Views.InputView>("InputView");
            cr.RegisterSingleton<ViewModels.InputViewModel>();
        }

        public void OnInitialized(Prism.Ioc.IContainerProvider container) { }
    }
}
