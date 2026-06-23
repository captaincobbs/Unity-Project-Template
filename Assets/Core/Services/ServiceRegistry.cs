using System;
using System.Collections.Generic;

namespace Assets.Core.Services
{
    /// <summary>Where all services register themselves to</summary>
    public class ServiceRegistry : IServiceRegistry
    {
        public IReadOnlyCollection<ServiceDescriptor> RegisteredServices => _services.Values;
        private readonly Dictionary<Type, ServiceDescriptor> _services = new();

        public void Register(ServiceRegistrationInfo registration, IService service)
        {
            if (!registration.ServiceType.IsInstanceOfType(service))
            {
                throw new InvalidOperationException($"{service.GetType().Name} is not assignable to {registration.ServiceType.Name}");
            }

            Type serviceType = registration.ServiceType;
            if (_services.ContainsKey(serviceType))
            {
                throw new InvalidOperationException($"Service {serviceType.Name} already registered");
            }

            ServiceDescriptor descriptor = CreateDescriptor(registration, service);

            _services.Add(serviceType, descriptor);
        }

        public bool IsRegistered<TService>() where TService : class, IService
        {
            return _services.ContainsKey(typeof(TService));
        }

        public IService GetService(Type serviceType)
        {
            if (TryGetService(serviceType, out IService service))
            {
                return service;
            }

            throw new InvalidOperationException($"Service {serviceType.Name} is not registered");
        }

        public TService GetService<TService>() where TService : class, IService
        {
            if (TryGetService(out TService service))
            {
                return service;
            }

            throw new InvalidOperationException($"Service {typeof(TService).Name} is not registered");
        }

        public bool TryGetService(Type serviceType, out IService service)
        {
            if (_services.TryGetValue(serviceType, out ServiceDescriptor descriptor))
            {
                service = descriptor.Service;
                return true;
            }
            service = null;
            return false;
        }

        public bool TryGetService<TService>(out TService service) where TService : class, IService
        {
            if (_services.TryGetValue(typeof(TService), out ServiceDescriptor descriptor))
            {
                service = (TService)descriptor.Service;
                return true;
            }

            service = null;
            return false;
        }

        public ServiceDescriptor GetDescriptor(Type serviceType)
        {
            if (TryGetDescriptor(serviceType, out ServiceDescriptor descriptor))
            {
                return descriptor;
            }

            throw new InvalidOperationException($"Service {serviceType.Name} is not registered");
        }

        public ServiceDescriptor GetDescriptor<TService>() where TService : class, IService
        {
            if (TryGetDescriptor<TService>(out ServiceDescriptor descriptor))
            {
                return descriptor;
            }

            throw new InvalidOperationException($"Service {typeof(TService).Name} is not registered");
        }

        public bool TryGetDescriptor(Type serviceType, out ServiceDescriptor descriptor)
        {
            return _services.TryGetValue(serviceType, out descriptor);
        }

        public bool TryGetDescriptor<TService>(out ServiceDescriptor descriptor) where TService : class, IService
        {
            return _services.TryGetValue(typeof(TService), out descriptor);
        }

        public IEnumerable<ServiceDescriptor> GetAllServices()
        {
            return _services.Values;
        }

        private static ServiceDescriptor CreateDescriptor(ServiceRegistrationInfo registration, IService service)
        {
            return new ServiceDescriptor(
                service,
                registration.ServiceType,
                registration.Dependencies,
                service.Weight,
                service.Priority,
                registration.FailureBehavior);
        }
    }
}
