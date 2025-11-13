using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// CircularViewModel is a container that contains  list of ExaminationCenter,Ministry and a single instance of Cicular
    /// </summary>
    public class CircularViewModel
    {
        /// <summary>
        /// Ministries represent list of Ministry 
        /// </summary>
        public List<SelectModel> Ministries { get; set; }
        /// <summary>
        /// Circular represent a single instance of Circular 
        /// </summary>
        public CircularModel Circular { get; set; }
        /// <summary>
        /// ExaminationCenters represent list of ExaminationCenter 
        /// </summary>
        public List<ExaminationCenterModel> ExaminationCenters { get; set; }
    }
}
