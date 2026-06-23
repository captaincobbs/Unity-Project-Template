using System;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ClientOnlyAttribute : Attribute
    {
    }
}
