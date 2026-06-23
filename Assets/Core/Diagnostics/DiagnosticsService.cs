using System;
using System.Threading;

using Assets.Core.Attributes;
using Assets.Core.Configuration;
using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Diagnostics
{
    /// <summary>Collects performance and diagnostic data at runtime.
    /// Handles debugging and performance monitoring.</summary>
    [RegisterService(typeof(IDiagnosticsService), InitializationFailureBehavior.RetryInitialization)]
    [DependsOn(typeof(IConfigurationService))]
    public sealed class DiagnosticsService : IDiagnosticsService
    {
        public int Weight => 1;
        public int Priority => 0;

        public UniTask InitializeAsync(IServiceRegistry registry, IProgress<float> progress, CancellationToken cancellation)
        {
            progress.Report(1f);
            throw new Exception("Test exception");
            Logger.Log("[Diagnostics] Initialized");
            return UniTask.CompletedTask;
        }

        public UniTask ShutdownAsync(CancellationToken cancellation)
        {
            Logger.Log("[Diagnostics] Shutdown");
            return UniTask.CompletedTask;
        }
    }
}
