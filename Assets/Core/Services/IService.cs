using System;
using System.Threading;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Services
{
    public interface IService
    {
        int Weight { get; }
        int Priority { get; }
        bool IsInitialized { get; }
        CancellationToken CancellationToken { get; }

        UniTask InitializeAsync(IServiceRegistry registry, IProgress<float> progress, CancellationToken cancellation);
        UniTask ShutdownAsync(CancellationToken cancellation);

        IProgress<float> ProgressReporter { get; }
    }
}
