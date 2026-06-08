using System;

using Assets.Core.Services;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class RegisterServiceAttribute : Attribute
    {
        public RegisterServiceAttribute(InitializationFailureBehavior failureBehavior = InitializationFailureBehavior.StopInitialization) { }
    }
}
