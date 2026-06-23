using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Services
{
    public sealed class ServiceInitializationTier
    {
        public int TierIndex { get; }
        public IReadOnlyList<ServiceDescriptor> Services { get; }
        public int TotalInitializationWeight { get; }
        public ServiceInitializationTier(int tierIndex, IReadOnlyList<ServiceDescriptor> services)
        {
            TierIndex = tierIndex;
            Services = services;
            TotalInitializationWeight = services.Sum(service => service.Weight);
        }
    }
}
