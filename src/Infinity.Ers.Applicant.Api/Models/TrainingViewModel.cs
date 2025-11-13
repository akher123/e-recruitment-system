using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// TrainingViewModel is a container for an instance of Training, list of Year, list of DurationType
    /// </summary>
    public class TrainingViewModel
    {
        /// <summary>
        /// Training represents an instance of Training
        /// </summary>
        public TrainingModel Training { get; set; }
        /// <summary>
        /// Years represent list of Year
        /// </summary>
        public List<SelectModel> Years { get; set; }
        /// <summary>
        /// DurationTypes DurationTypes list of DurationType
        /// </summary>
        public List<SelectModel> DurationTypes { get; set; }
        
    }
}