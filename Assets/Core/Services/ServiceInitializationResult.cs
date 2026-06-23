using System;

namespace Assets.Core.Services
{
    public sealed class ServiceInitializationResult
    {
        public ServiceDescriptor Descriptor { get; }
        public bool WasSuccessful { get; }
        public TimeSpan InitializationDuration { get; }
        public Exception Exception { get; }

        public ServiceInitializationResult(ServiceDescriptor descriptor, bool wasSuccessful, TimeSpan initializationDuration, Exception exception = null)
        {
            Descriptor = descriptor;
            WasSuccessful = wasSuccessful;
            InitializationDuration = initializationDuration;
            Exception = exception;
        }
    }
}
