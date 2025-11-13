using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.IdentityServer.Models
{
    public class RoleFeatureViewModel
    {
        public List<Configuration.ServiceModel.RoleFeatureModel> RoleFeatures{ get; set; }
        public Role Role { get; set; }
        
    }
}