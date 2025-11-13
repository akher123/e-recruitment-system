using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.Configuration.ServiceModel;

namespace Infinity.Ers.Configuration
{
    public interface IRoleFeatureService
    {
    
        bool SaveRoleFeatures(string roleId, Infinity.Ers.Configuration.ServiceModel.RoleFeatureModel[] roleFeatures);
        List<RoleFeatureModel> GetRoleFeatures(string roleId);
    }
}
