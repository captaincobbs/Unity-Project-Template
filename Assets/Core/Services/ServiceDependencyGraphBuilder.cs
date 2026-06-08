using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Services
{
    public class ServiceDependencyGraphBuilder
    {
        public IReadOnlyList<ServiceInitializationTier> Build(IEnumerable<ServiceDescriptor> services)
        {

        }

        public void Validate(IEnumerable<ServiceDescriptor> services)
        {

        }
    }
}
