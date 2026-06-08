using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Assets.Core.Services
{
    public sealed class ServiceInitializationTier
    {
        public int TierIndex { get; }
        public IReadOnlyList<IService> Services { get; }
        public int TotalInitializationWeight { get; }
        public ServiceInitializationTier(int tierIndex, IReadOnlyList<IService> services)
        {
            TierIndex = tierIndex;
            Services = services;
            TotalInitializationWeight = services.Sum(service => service.Weight);
        }
    }
}
