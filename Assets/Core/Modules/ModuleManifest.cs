using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Modules
{
    /// <summary>Data class representing the raw metadata of a single module version</summary>
    public class ModuleManifest
    {
        public string ID;
        public string ModuleVersion;
        public string[] SupportedVersions;
        public string Name;
        public string Description;
        public string Author;
        public string ModPageURL;
        public string RequiredModules;
        public string DependentModules;
        public string IncompatibleModules;
        public string Plugins;
        public string ModType;
    }
}
