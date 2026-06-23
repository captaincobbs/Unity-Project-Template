using System;
using System.Threading;

using Assets.Core.Attributes;
using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Configuration
{
    /// <summary>Manages game-wide settings and platform-specific loading/saving them to a config file.</summary>
    [RegisterService(typeof(IConfigurationService))]
    public class ConfigurationService : IConfigurationService
    {
        public int Weight => 1;
        public int Priority => 0;

        public UniTask InitializeAsync(IServiceRegistry registry, IProgress<float> progress, CancellationToken cancellation)
        {
            Logger.Log("[Configuration] Initialized");
            progress.Report(1f);
            return UniTask.CompletedTask;
        }

        public UniTask ShutdownAsync(CancellationToken cancellation)
        {
            Logger.Log("[Configuration] Shutdown");
            return UniTask.CompletedTask;
        }
    }
}
