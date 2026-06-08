using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public class DependsOnAttribute : Attribute
    {
        public IReadOnlyList<Type> DependencyTypes { get; }

        public DependsOnAttribute(params Type[] types)
        {
            DependencyTypes = types;
        }
    }
}
