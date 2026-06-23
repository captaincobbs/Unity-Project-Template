using System;

using UnityEngine;

namespace Assets.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class SupportedPlatformsAttribute : Attribute
    {
        public RuntimePlatform[] Platforms { get; }

        public SupportedPlatformsAttribute(params RuntimePlatform[] platforms)
        {
            Platforms = platforms;
        }
    }
}
