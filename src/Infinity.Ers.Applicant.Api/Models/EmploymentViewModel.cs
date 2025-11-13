using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// EmploymentViewModel is a container that contains an instance of Employment
    /// and list of EmploymentType
    /// </summary>
    public class EmploymentViewModel
    {
        /// <summary>
        /// Employment represents an instance of Employment
        /// </summary>
        public EmploymentModel Employment { get; set; }
        /// <summary>
        /// EmploymentTypes represents a list  of EmploymentType
        /// </summary>
        public List<SelectModel> EmploymentTypes { get; set; }
    }
}
