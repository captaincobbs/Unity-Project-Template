using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;

using Assets.Core.Services;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Bootstrap
{
    public class DesktopBootstrapper : Bootstrapper
    {
        protected override UniTask OnPostInitializationAsync(CancellationToken cancellation)
        {
            return UniTask.CompletedTask;
        }

        protected override UniTask OnPostShutdownAsync(CancellationToken cancellation)
        {
            return UniTask.CompletedTask;
        }

        protected override UniTask OnPreInitializationAsync(CancellationToken cancellation)
        {
            return UniTask.CompletedTask;
        }

        protected override UniTask OnPreShutdownAsync(CancellationToken cancellation)
        {
            return UniTask.CompletedTask;
        }

        protected override UniTask OnStartupFinishedAsync(CancellationToken cancellation)
        {
            return UniTask.CompletedTask;
        }
    }
}
