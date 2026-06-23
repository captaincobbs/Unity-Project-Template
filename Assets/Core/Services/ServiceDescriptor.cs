using System;
using System.Collections.Generic;

namespace Assets.Core.Services
{
    public sealed class ServiceDescriptor
    {
        public IService Service { get; }
        public Type ServiceType { get; }
        public IReadOnlyList<Type> Dependencies { get; }
        public int Weight { get; }
        public int Priority { get; }
        public InitializationFailureBehavior FailureBehavior { get; }

        public ServiceDescriptor(IService service, Type serviceType, IReadOnlyList<Type> depedencies, int weight, int priority, InitializationFailureBehavior failureBehavior)
        {
            Service = service;
            ServiceType = serviceType;
            Dependencies = depedencies;
            Weight = weight;
            Priority = priority;
            FailureBehavior = failureBehavior;
        }
    }
}
