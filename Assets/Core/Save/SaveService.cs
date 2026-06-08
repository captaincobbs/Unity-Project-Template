using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Save
{
    /// <summary>Handles saving / loading the game state to disk. Orchestrates invoking saves on all relevant system.</summary>
    public class SaveService : IService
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
