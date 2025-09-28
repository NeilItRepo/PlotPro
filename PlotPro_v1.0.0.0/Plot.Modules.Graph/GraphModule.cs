using Prism.Ioc;
using Prism.Modularity;

namespace Plot.Modules.Graph
{
    public sealed class GraphModule : IModule
    {
        public void RegisterTypes(IContainerRegistry cr)
        {
            cr.RegisterForNavigation<Views.GraphView>("GraphView");
            //cr.RegisterSingleton<ViewModels.GraphViewModel>();
        }

        public void OnInitialized(Prism.Ioc.IContainerProvider container) { }
    }
}
