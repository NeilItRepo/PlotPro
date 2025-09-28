using Prism.Ioc;
using Prism.Modularity;
using Plot.Infrastructure.Serialization.Factory;

namespace Plot.Serialization.Xml
{

    /// <summary>
    /// A module that registers the XML configuration serializer into the dependency injection container.
    /// </summary>
    public sealed class XmlSerializationModule : IModule
    {

        /// <summary>
        /// Registers the XmlConfigSerializer as a singleton implementation of IConfigSerializer.
        /// </summary>
        /// <param name="cr">The container registry used to register types.</param>
        public void RegisterTypes(IContainerRegistry cr)
        {
            // Contribute XML serializer to the factory (Enumerable multi-registration)
            cr.RegisterSingleton<IConfigSerializer, XmlConfigSerializer>();
        }


        /// <summary>
        /// Called when the module is initialized. No initialization logic is required here.
        /// </summary>
        /// <param name="container">The container provider used during initialization.</param>
        public void OnInitialized(IContainerProvider container) { }
    }
}
