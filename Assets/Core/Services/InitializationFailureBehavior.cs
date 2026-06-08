using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Services
{
    public enum InitializationFailureBehavior
    {
        StopInitialization,
        ContinueInitialization,
        RetryInitialization
    }
}
