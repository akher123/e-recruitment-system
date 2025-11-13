using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class GradeModel
    {
        public int GradeId { get; set; }
        [Required(ErrorMessage = "Grade name is requiered.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string GradeName { set; get; }
        [Required(ErrorMessage = "Grade code is requiered.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and Maximum 6 characters.", MinimumLength = 1)]
        public string GradeCode { get; set; }
        [Required(ErrorMessage = "Basic salary is requiered.")]
        [Range(3000, 500000, ErrorMessage = "Salary must be between 3000 and 500000")]
        public double BasicSalary { get; set; }
        [Required(ErrorMessage = "Gross salary is requiered.")]
        [Range(3000, 1000000, ErrorMessage = "Salary must be between 3000 and 1000000")]
        public double GrossSalary { get; set; }
        [Required(ErrorMessage = "Some description is requiered.")]
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

    }
}
