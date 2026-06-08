using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Services
{
    /// <summary>Where all services register themselves to</summary>
    public class ServiceRegistry
    {
        public IReadOnlyCollection<ServiceDescriptor> RegisteredServices { get; }

        public void Register<TService>(TService service) where TService : class, IService
        {

        }

        public bool IsRegistered<TService>() where TService : class, IService
        {

        }

        public TService GetService<TService>() where TService : class, IService
        {

        }

        public bool TryGetService<TService>(out TService service) where TService : class, IService
        {
        }

        public object GetService(Type serviceType)
        {

        }

        public IEnumerable<ServiceDescriptor> GetAllServices()
        {

        }
    }
}
