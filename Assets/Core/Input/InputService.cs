using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Input
{
    /// <summary>Abstracts user input for multi-platform support. Manages key/mouse/gamepad input mapping and rebinding.</summary>
    public class InputService : IService
    {
        public float GetAxis(string name)
        {

        }

        public bool IsActionPressed(string action)
        {

        }

        public UniTask InitializeAsync(IServiceInitializationContext context, CancellationToken cancellation)
        {
            throw new NotImplementedException();
        }

        public UniTask ShutdownAsync(CancellationToken cancellation)
        {
            throw new NotImplementedException();
        }

        public Action<string> OnActionTriggered;

        public int Weight => throw new NotImplementedException();

        public int Priority => throw new NotImplementedException();

        public bool IsInitialized => throw new NotImplementedException();

        public CancellationToken CancellationToken => throw new NotImplementedException();

        public IProgress<float> ProgressReporter => throw new NotImplementedException();
    }
}
