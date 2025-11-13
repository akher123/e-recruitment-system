using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public  class ExaminationCenterModel
    {
        public int ExaminationCenterId { get; set; }
        [Required(ErrorMessage = "Examination center code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string ExamCenterCode { get; set; }
        [Required(ErrorMessage = "Examination center name is required.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Registration number from is required")]
        [Range(1, 900001, ErrorMessage = "Please enter valid number for registration from.")]
        public int RegNumberFrom { get; set; }
        [Required(ErrorMessage = "Registration number to is required")]
        [Range(100000, 1000000, ErrorMessage = "Please enter valid number for registration to.")]
        public int RegNumberTo { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
