using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class ExamTypeModel
    {
        public int ExamTypeId { get; set; }
        [Required(ErrorMessage = "Exam type name is required.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and maximum length 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Exam type code is required.")]
        [StringLength(6, ErrorMessage = "Remarks minimum  1 character and maximum length 6 characters.", MinimumLength = 1)]
        public string ExamTypeCode { get; set; }
        [Required(ErrorMessage = "Some description is required.")]
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and maximum length 250 characters.", MinimumLength = 4)]
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
       
    }
}
