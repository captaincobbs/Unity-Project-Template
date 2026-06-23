using System;
using System.Collections.Generic;
using System.Threading;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Services
{
    public interface IServiceManager
    {
        float InitializationProgress { get; }
        IReadOnlyCollection<ServiceInitializationResult> InitializationResults { get; }
        IReadOnlyList<ServiceInitializationTier> InitializationTiers { get; }
        bool IsInitialized { get; }
        IReadOnlyDictionary<Type, float> ServiceProgress { get; }

        float GetServiceProgress(Type serviceType);
        float GetServiceProgress<TService>() where TService : class, IService;
        UniTask InitializeAsync(CancellationToken cancellation = default);
        void Reset();
        UniTask ShutdownAsync(CancellationToken cancellation = default);
    }
}