using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// ApplicationViewModel is a container for an Application,Exam Centers, Cadre types
    /// </summary>
    public class ApplicationViewModel
    {
        /// <summary>
        /// Applicantion is an instance of an application.
        /// </summary>
        public ApplicationStoreModel Applicantion { get; set; }
        /// <summary>
        /// List of ExamCenter
        /// </summary>
        public List<SelectModel> ExamCenters { get; set; }
        /// <summary>
        /// List of CadreType
        /// </summary>
        public List<SelectModel> CadreTypes { get; set; }
    }
}
