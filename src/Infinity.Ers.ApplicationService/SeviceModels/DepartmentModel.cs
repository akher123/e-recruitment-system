using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class DepartmentModel
    {
        public int DepartmentId { get; set; }
        [Required(ErrorMessage = "Department Code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string DepartmentCode { get; set; }
        [Required(ErrorMessage = "Department Name is required.")]
        [StringLength(250, ErrorMessage = "Department name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid department name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
