using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// ApplicantResultViewModel is a container that contains applicant's result, list of examination type, list of curculars, list of circular details
    /// non-cadre circular detail, total register applicants, total number of notification.
    /// </summary>
    public class ApplicantResultViewModel
    {
        /// <summary>
        /// ApplicantResult represents result for applicants
        /// </summary>
        public ApplicantResultModel ApplicantResult { get; set; }
        /// <summary>
        /// ExamTypes represent list of examination type example: preliminary, written and viva
        /// </summary>
        public List<SelectModel> ExamTypes { get; set; }
        /// <summary>
        /// Circulars represent list of Circular
        /// </summary>
        public List<SelectModel> Circulars { get; set; }
        /// <summary>
        /// CircularDetails represent list of CircularDetail
        /// </summary>
        public List<SelectModel> CircularDetails { get; set; }
    }
}
