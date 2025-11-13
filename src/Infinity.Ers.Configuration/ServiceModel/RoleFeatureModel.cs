using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Configuration.ServiceModel
{
    public class RoleFeatureModel
    {
        public string RoleId { get; set; }
        public int FeatureKey { get; set; }
        public string ModuleName { get; set; }
        public string FeatureName { get; set; }
        public bool IsAssigned { get; set; }
    }
}
