using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class EmploymentModel
    {
       
        public int EmploymentId { get; set; }
        public System.Guid ApplicantId { get; set; }
        [Required(ErrorMessage = "Please select employment type.")]
        public int EmploymentTypeId { get; set; }
        [Required(ErrorMessage = "Company name is required")]
        [StringLength(250, ErrorMessage = "Company name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Responsibility is required.")]
        [StringLength(250, ErrorMessage = "Responsibility minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string Responsibilities { get; set; }
        [Required(ErrorMessage = "Company business is required.")]
        [StringLength(250, ErrorMessage = "Company business minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string CompanyBusiness { get; set; }
        [Required(ErrorMessage = "Designation is required.")]
        [StringLength(250, ErrorMessage = "Designation minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid designation.")]
        public string Designation { get; set; }
        [Required(ErrorMessage = "Company location is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string CompanyLocation { get; set; }
        [Required(ErrorMessage = "Department is required.")]
        [StringLength(250, ErrorMessage = "Department minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid department.")]
        public string Department { get; set; }
        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "FormDate is required.")]
        public System.DateTime FormDate { get; set; }
        [DataType(DataType.DateTime)]
        public Nullable<System.DateTime> ToDate { get; set; }
        public bool IsContinue { get; set; }
        [Required(ErrorMessage = "Salary is required")]
        [Range(3000, 1000000, ErrorMessage = "Salary must be between 3000 and 10000000")]
        public Nullable<double> Salary { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual ApplicantModel Applicant { get; set; }
        public virtual EmploymentTypeModel EmploymentType{ get; set; }
    }
}
