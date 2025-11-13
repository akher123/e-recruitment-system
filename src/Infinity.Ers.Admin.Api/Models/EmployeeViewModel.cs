using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// EmployeeViewModel is a container that contains a single instance of Employee,list of Department,list of Gender,list of Designation,list of Religion
    /// </summary>
    public class EmployeeViewModel
    {
        /// <summary>
        /// Employee represents a single instance of Employee
        /// </summary>
        public EmployeeModel Employee { get; set; }
        /// <summary>
        /// Departments represent list of Department
        /// </summary>
        public List<SelectModel> Departments { get; set; }
        /// <summary>
        /// Genders represent list of Gender
        /// </summary>
        public List<SelectModel> Genders { get; set; }
        /// <summary>
        /// Designations represent list of Designation
        /// </summary>
        public List<SelectModel> Designations { get; set; }
        /// <summary>
        /// Religions represent list of Religion
        /// </summary>
        public List<SelectModel> Religions { get; set; }

    }
}