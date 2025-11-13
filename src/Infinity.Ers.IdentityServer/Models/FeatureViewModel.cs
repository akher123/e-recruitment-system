using Infinity.Ers.Configuration.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.IdentityServer.Models
{
    public class FeatureViewModel
    {
        public List<SelectModel> Modules { get; set; }
        public Infinity.Ers.Configuration.ServiceModel.FeatureModel Feature { get; set; }
       
    }
}