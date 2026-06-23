using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using Assets.Core.Attributes;

using UnityEngine;

namespace Assets.Core.Services
{
    public static class ServiceDiscovery
    {
        public static IEnumerable<ServiceRegistrationInfo> DiscoverServices(IEnumerable<Assembly> assemblies)
        {
            foreach (Assembly assembly in assemblies)
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if (!type.IsClass || type.IsAbstract || !typeof(IService).IsAssignableFrom(type))
                    {
                        continue;
                    }

                    RegisterServiceAttribute registerAttribute = type.GetCustomAttribute<RegisterServiceAttribute>();
                    if (!type.IsDefined(typeof(RegisterServiceAttribute), inherit: false))
                    {
                        continue;
                    }

                    ValidateMetadata(type);

                    ServiceRegistrationInfo registration = BuildRegistrationInfo(type);
                    if (!IsSupported(registration))
                    {
                        continue;
                    }

                    yield return registration;
                }
            }
        }

        private static void ValidateMetadata(Type implementationType)
        {
            RegisterServiceAttribute registerAttribute = implementationType.GetCustomAttribute<RegisterServiceAttribute>();

            if (registerAttribute == null)
            {
                throw new InvalidOperationException($"{implementationType.Name} is missing RegisterServiceAttribute.");
            }

            if (!registerAttribute.ServiceType.IsAssignableFrom(implementationType))
            {
                throw new InvalidOperationException($"{implementationType.Name} does not implement {registerAttribute.ServiceType.Name}.");
            }

            if (!implementationType.IsAssignableFrom(typeof(IService)))
            {
                throw new InvalidOperationException($"{implementationType.Name} does not implement IService");
            }

            if (typeof(IService) == implementationType)
            {
                throw new InvalidOperationException($"{implementationType} cannot be IService");
            }

            bool dedicatedServerOnly = implementationType.IsDefined(typeof(DedicatedServerOnlyAttribute), false);
            bool clientOnly = implementationType.IsDefined(typeof(ClientOnlyAttribute), false);
            if (dedicatedServerOnly && clientOnly)
            {
                throw new InvalidOperationException($"{implementationType.Name} cannot be both DedicatedServerOnly and ClientOnly.");
            }
        }

        private static bool IsSupported(ServiceRegistrationInfo registration)
        {
            if (registration.SupportedPlatforms.Count > 0)
            {
                if (!registration.SupportedPlatforms.Contains(
                        Application.platform))
                {
                    return false;
                }
            }

            if (Application.isBatchMode)
            {
                return registration.RunsOnDedicatedServer;
            }

            return registration.RunsOnClient;
        }

        private static ServiceRegistrationInfo BuildRegistrationInfo(
    Type implementationType)
        {
            RegisterServiceAttribute registerAttribute = implementationType.GetCustomAttribute<RegisterServiceAttribute>();
            SupportedPlatformsAttribute platformAttribute = implementationType.GetCustomAttribute<SupportedPlatformsAttribute>();
            DependsOnAttribute[] dependencyAttributes = implementationType.GetCustomAttributes<DependsOnAttribute>().ToArray();

            List<Type> dependencies = new();

            foreach (DependsOnAttribute attribute in dependencyAttributes)
            {
                dependencies.AddRange(attribute.DependencyTypes);
            }

            bool dedicatedServerOnly = implementationType.IsDefined(typeof(DedicatedServerOnlyAttribute), false);

            bool clientOnly = implementationType.IsDefined(typeof(ClientOnlyAttribute), false);

            bool runsOnDedicatedServer = true;
            bool runsOnClient = true;

            if (dedicatedServerOnly)
            {
                runsOnClient = false;
            }

            if (clientOnly)
            {
                runsOnDedicatedServer = false;
            }

            return new ServiceRegistrationInfo(
                implementationType,
                registerAttribute.ServiceType,
                dependencies,
                registerAttribute.FailureBehavior,
                platformAttribute?.Platforms ?? Array.Empty<RuntimePlatform>(),
                runsOnDedicatedServer,
                runsOnClient);
        }
    }
}
