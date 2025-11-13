using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// EmploymentViewModel is a container that contains an instance of ExamInstitute,
    /// list of Division, list of District and list of Upazila
    /// </summary>
    public class ExamInstituteViewModel
    {
        /// <summary>
        /// ExamInstitute represents an instance of ExamInstitute
        /// </summary>
        public ExamInstituteModel ExamInstitute { get; set; }
        /// <summary>
        /// Divisions represent list of Division
        /// </summary>
        public List<SelectModel> Divisions { get; set; }
        /// <summary>
        /// Districts represent list of District
        /// </summary>
        public List<SelectModel> Districts { get; set; }
        /// <summary>
        /// Upazilas represent list of Upazila
        /// </summary>
        public List<CodeSelectModel> Upazilas { get; set; }
    }
}
