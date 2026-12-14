using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;

namespace EasyEPlanner.Properties
{
    /// <summary>
    /// Resource managers that load the app's neutral resources directly.
    /// Default satellite probing reflects assembly attributes, including an
    /// EPLAN-only attribute unavailable when standalone builds omit EPLAN DLLs.
    /// </summary>
    internal sealed class EplanResourceManager : ResourceManager
    {
        private readonly Assembly resourceAssembly;
        private readonly object resourceSetLock = new object();
        private ResourceSet resourceSet;

        public EplanResourceManager(string baseName, Assembly assembly)
            : base(baseName, assembly)
        {
            resourceAssembly = assembly;
        }

        protected override ResourceSet InternalGetResourceSet(
            CultureInfo culture, bool createIfNotExists, bool tryParents)
        {
            if (resourceSet != null || !createIfNotExists)
                return resourceSet;

            lock (resourceSetLock)
            {
                if (resourceSet == null)
                {
                    string resourceName = BaseName + ".resources";
                    Stream stream = resourceAssembly
                        .GetManifestResourceStream(resourceName);
                    if (stream == null)
                        return null;

                    resourceSet = new ResourceSet(stream);
                }
            }

            return resourceSet;
        }
    }

    internal sealed class EplanComponentResourceManager :
        ComponentResourceManager
    {
        private readonly Assembly resourceAssembly;
        private readonly string resourceBaseName;
        private readonly object resourceSetLock = new object();
        private ResourceSet resourceSet;

        public EplanComponentResourceManager(Type resourceSource)
            : base(resourceSource)
        {
            resourceAssembly = resourceSource.Assembly;
            resourceBaseName = resourceSource.FullName;
        }

        protected override ResourceSet InternalGetResourceSet(
            CultureInfo culture, bool createIfNotExists, bool tryParents)
        {
            if (resourceSet != null || !createIfNotExists)
                return resourceSet;

            lock (resourceSetLock)
            {
                if (resourceSet == null)
                {
                    Stream stream = resourceAssembly.GetManifestResourceStream(
                        resourceBaseName + ".resources");
                    if (stream == null)
                        return null;

                    resourceSet = new ResourceSet(stream);
                }
            }

            return resourceSet;
        }
    }
}
