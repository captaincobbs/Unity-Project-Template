using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Services
{
    public class ServiceInitializationResult
    {
        public Type ServiceType { get; }
        public bool WasSuccessful { get; }
        public TimeSpan InitializationDuration { get; }
        public Exception Exception { get; }
    }
}
