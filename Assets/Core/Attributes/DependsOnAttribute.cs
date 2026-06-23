using System;
using System.Collections.Generic;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DependsOnAttribute : Attribute
    {
        public IReadOnlyList<Type> DependencyTypes { get; }

        public DependsOnAttribute(params Type[] types)
        {
            DependencyTypes = types;
        }
    }
}
