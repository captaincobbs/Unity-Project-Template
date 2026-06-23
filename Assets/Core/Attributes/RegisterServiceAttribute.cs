using System;

using Assets.Core.Services;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class RegisterServiceAttribute : Attribute
    {
        public Type ServiceType { get; }
        public InitializationFailureBehavior FailureBehavior { get; }

        public RegisterServiceAttribute(Type interfaceType, InitializationFailureBehavior failureBehavior = InitializationFailureBehavior.StopInitialization)
        {
            ServiceType = interfaceType;
            FailureBehavior = failureBehavior;
        }
    }
}
