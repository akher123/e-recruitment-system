using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// CircularDetailViewModel is a container that contains a single instance of Cicular, CircularDetail and  list of ExaminationCenter
    /// </summary>
    public class CircularDetailViewModel
    {  /// <summary>
       /// Circular represents a single instance of Cicular
       /// </summary>
        public CircularModel Circular { get; set; }
        /// <summary>
        /// CircularDetail represents a single instance of CircularDetail 
        /// </summary>
        public CircularDetailModel CircularDetail { get; set; }
        /// <summary>
        /// ExaminationCenters represent list of ExaminationCenter
        /// </summary>
        public List<ExaminationCenterModel> ExaminationCenters { get; set; }
    }
}
