using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class ResultModel
    {
        public int ResultId { get; set; }
        [Required(ErrorMessage = "Please select an exam category.")]
        public int ExamCategoryId { get; set; }
        [Required(ErrorMessage = "Result code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string ResultCode { get; set; }
        [Required(ErrorMessage = "Result name is required.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Name { get; set; }
        [Required(ErrorMessage = "Minimum GPA is required.")]
        [Range(0, 5, ErrorMessage = "Invalid GPA")]
        public double MinGPA { get; set; }
        [Required(ErrorMessage = "Maximum GPA is required.")]
        [Range(0, 5, ErrorMessage = "Invalid GPA")]
        public double MaxGPA { get; set; }
        [Required(ErrorMessage = "Some description is required.")]
        [StringLength(200, ErrorMessage = "Description minimum 4 characters and maximum 200 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual ExamCategoryModel ExamCategory { get; set; }
    }
}
