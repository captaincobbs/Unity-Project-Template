using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Localization
{
    /// <summary>Manages in-game text for multiple languages.
    /// Loads and caches localization tables and provides APIs to fetch translated strings.</summary>
    public class LocalizationService : IService
    {
        public int Weight => throw new NotImplementedException();

        public int Priority => throw new NotImplementedException();

        public bool IsInitialized => throw new NotImplementedException();

        public CancellationToken CancellationToken => throw new NotImplementedException();

        public IProgress<float> ProgressReporter => throw new NotImplementedException();

        public UniTask InitializeAsync(IServiceInitializationContext context, CancellationToken cancellation)
        {
            throw new NotImplementedException();
        }

        public UniTask ShutdownAsync(CancellationToken cancellation)
        {
            throw new NotImplementedException();
        }
    }
}
