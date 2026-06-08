using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Assets.Core.Services
{
    public class ServiceDescriptor
    {
        public IService Service { get; }
        public Type ServiceType { get; }
        public IReadOnlyList<Type> Depedencies { get; }
        public int Weight { get; }
        public int Priority { get; }
        public bool IsInitialized { get; }
        public InitializationFailureBehavior FailureBehavior { get; }

        public ServiceDescriptor(IService service, IReadOnlyList<Type> depedencies, int weight, int priority, InitializationFailureBehavior failureBehavior)
        {
            Service = service;
            ServiceType = service.GetType();
            Depedencies = depedencies;
            Weight = weight;
            Priority = priority;
            FailureBehavior = failureBehavior;
        }

        public void MarkInitialized()
        {

        }

        public void MarkFailed(Exception exception)
        {

        }
    }
}
