using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// BasicSeatPlanViewModel is a container that contains a single instance of BasicSeatPlan, list of Circular, list of CircularDetail, and list of ExamType
    /// </summary>
    public class BasicSeatPlanViewModel
    {
        /// <summary>
        /// BasicSeatPlan represents a single instance of BasicSeatPlan, list of Circular, list of CircularDetail, and list of ExamType
        /// </summary>
        public BasicSeatPlanModel BasicSeatPlan { get; set; }
        /// <summary>
        /// Circulars represents list of Circular
        /// </summary>
        public List<SelectModel> Circulars { get; set; }
        /// <summary>
        /// CircularDetails represents list of CircularDetail
        /// </summary>
        public List<SelectModel> CircularDetails { get; set; }
        /// <summary>
        /// ExamTypes represents list of ExamType
        /// </summary>
        public List<SelectModel> ExamTypes { get; set; }
    }
}
