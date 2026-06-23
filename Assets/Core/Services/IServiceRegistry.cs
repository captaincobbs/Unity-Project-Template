using System;
using System.Collections.Generic;

namespace Assets.Core.Services
{
    public interface IServiceRegistry
    {
        IReadOnlyCollection<ServiceDescriptor> RegisteredServices { get; }

        IEnumerable<ServiceDescriptor> GetAllServices();
        ServiceDescriptor GetDescriptor(Type serviceType);
        ServiceDescriptor GetDescriptor<TService>() where TService : class, IService;
        IService GetService(Type serviceType);
        TService GetService<TService>() where TService : class, IService;
        bool IsRegistered<TService>() where TService : class, IService;
        void Register(ServiceRegistrationInfo registration, IService service);
        bool TryGetDescriptor(Type serviceType, out ServiceDescriptor descriptor);
        bool TryGetDescriptor<TService>(out ServiceDescriptor descriptor) where TService : class, IService;
        bool TryGetService(Type serviceType, out IService service);
        bool TryGetService<TService>(out TService service) where TService : class, IService;
    }
}