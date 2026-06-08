using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Modules
{
    /// <summary>Interface that a mod's main class must implement to be recognized as valid.</summary>
    public interface IModule
    {
        void Initialize();
        void Shutdown();
        void RegisterContent();
        void RegisterServices();
    }
}
