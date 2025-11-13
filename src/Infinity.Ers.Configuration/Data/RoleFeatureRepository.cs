using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.Configuration.Data
{
    public class RoleFeatureRepository : CompanyConfigRepository<Infinity.Ers.Configuration.Models.RoleFeature>, IRoleFeatureRepository
    {
        public RoleFeatureRepository(ConfigurationDbContext context) : base(context)
        {
        }

      
    }
}