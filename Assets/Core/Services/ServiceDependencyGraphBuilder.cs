using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Services
{
    public static class ServiceDependencyGraphBuilder
    {
        public static IReadOnlyList<ServiceInitializationTier> Build(IEnumerable<ServiceDescriptor> services)
        {
            List<ServiceDescriptor> descriptors = services.ToList();

            Dictionary<Type, ServiceDescriptor> descriptorLookup = BuildLookup(descriptors);

            Validate(descriptors, descriptorLookup);

            Dictionary<Type, HashSet<Type>> dependents = BuildDependencyGraph(descriptors);

            return BuildTiers(descriptors, descriptorLookup, dependents);
        }

        private static Dictionary<Type, ServiceDescriptor> BuildLookup(IReadOnlyCollection<ServiceDescriptor> descriptors)
        {
            Dictionary<Type, ServiceDescriptor> lookup = new();

            foreach (ServiceDescriptor descriptor in descriptors)
            {
                if (!lookup.TryAdd(descriptor.ServiceType, descriptor))
                {
                    throw new InvalidOperationException($"Duplicate registration detected for {descriptor.ServiceType.FullName}");
                }
            }

            return lookup;
        }

        private static void Validate(IReadOnlyCollection<ServiceDescriptor> descriptors, IReadOnlyDictionary<Type, ServiceDescriptor> descriptorLookup)
        {
            foreach (ServiceDescriptor descriptor in descriptors)
            {
                foreach (Type dependency in descriptor.Dependencies)
                {
                    if (dependency == descriptor.ServiceType)
                    {
                        throw new InvalidOperationException(
                            $"Service {descriptor.ServiceType.FullName} depends on itself.");
                    }

                    if (!descriptorLookup.ContainsKey(
                        dependency))
                    {
                        throw new InvalidOperationException(
                            $"Missing dependency detected: {descriptor.ServiceType.FullName} depends on {dependency.FullName}");
                    }
                }
            }
        }

        private static Dictionary<Type, HashSet<Type>> BuildDependencyGraph(IReadOnlyCollection<ServiceDescriptor> descriptors)
        {
            Dictionary<Type, HashSet<Type>> dependents = new();

            foreach (ServiceDescriptor descriptor in descriptors)
            {
                foreach (Type dependency in descriptor.Dependencies)
                {
                    if (!dependents.TryGetValue(dependency, out HashSet<Type> dependentServices))
                    {
                        dependentServices = new();
                        dependents[dependency] = dependentServices;
                    }

                    dependentServices.Add(descriptor.ServiceType);
                }
            }

            return dependents;
        }

        private static IReadOnlyList<ServiceInitializationTier> BuildTiers(IReadOnlyCollection<ServiceDescriptor> descriptors, IReadOnlyDictionary<Type, ServiceDescriptor> descriptorLookup, IReadOnlyDictionary<Type, HashSet<Type>> dependents)
        {
            Dictionary<Type, int> dependencyCounts = 
                descriptors.ToDictionary(
                    descriptor => descriptor.ServiceType, 
                    descriptor => descriptor.Dependencies.Count);

            List<ServiceInitializationTier> tiers = new();

            List<Type> readyServices = dependencyCounts
                .Where(pair => pair.Value == 0)
                .Select(pair => pair.Key)
                .ToList();

            int tierIndex = 0;
            while (readyServices.Count > 0)
            {
                List<Type> currentTierServiceTypes = readyServices;

                readyServices = new List<Type>();

                List<ServiceDescriptor> currentTierServices = currentTierServiceTypes
                        .Select(type => descriptorLookup[type])
                        .OrderByDescending(descriptor => descriptor.Priority)
                        .ToList();

                tiers.Add(new ServiceInitializationTier(tierIndex++, currentTierServices));

                foreach (Type serviceType in currentTierServiceTypes)
                {
                    if (!dependents.TryGetValue(serviceType, out HashSet<Type> dependentServices))
                    {
                        continue;
                    }

                    foreach (Type dependent in dependentServices)
                    {
                        dependencyCounts[dependent]--;

                        if (dependencyCounts[dependent] == 0)
                        {
                            readyServices.Add(dependent);
                        }
                    }
                }
            }

            ValidateNoCycles(dependencyCounts);

            return tiers;
        }

        private static void ValidateNoCycles(IReadOnlyDictionary<Type, int> dependencyCounts)
        {
            Type[] remainingServices = dependencyCounts
                .Where(pair => pair.Value > 0)
                .Select(pair => pair.Key)
                .ToArray();

            if (remainingServices.Length == 0)
            {
                return;
            }

            throw new InvalidOperationException($"Services participate in a dependency cycle: {string.Join(", ", remainingServices.Select(type => type.Name))}");
        }
    }
}