using System;
using System.Collections.Generic;

using UnityEngine;

namespace Assets.Core.Services
{
    public sealed class ServiceRegistrationInfo
    {
        public Type ImplementationType { get; }

        public Type ServiceType { get; }

        public IReadOnlyList<Type> Dependencies { get; }

        public InitializationFailureBehavior FailureBehavior { get; }

        public IReadOnlyCollection<RuntimePlatform> SupportedPlatforms { get; }

        public bool RunsOnDedicatedServer { get; }

        public bool RunsOnClient { get; }

        public ServiceRegistrationInfo(Type implementationType, Type serviceType,
            IReadOnlyList<Type> dependencies,InitializationFailureBehavior failureBehavior,
            IReadOnlyCollection<RuntimePlatform> supportedPlatforms,
            bool runsOnDedicatedServer, bool runsOnClient)
        {
            ImplementationType = implementationType;
            ServiceType = serviceType;
            Dependencies = dependencies;
            FailureBehavior = failureBehavior;
            SupportedPlatforms = supportedPlatforms;
            RunsOnDedicatedServer = runsOnDedicatedServer;
            RunsOnClient = runsOnClient;
        }
    }
}
