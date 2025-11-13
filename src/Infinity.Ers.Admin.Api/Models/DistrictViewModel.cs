using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// DistrictViewModel is a container that contains  list of Divission and a single instance of District
    /// </summary>
    public class DistrictViewModel
    {
        /// <summary>
        /// Divissions represent list of Divission 
        public List<SelectModel> Divissions { get; set; }
        /// <summary>
        /// District represents a single instance of District
        /// </summary>
        public DistrictModel District { get; set; }
    }
}
