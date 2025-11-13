
namespace Infinity.Ers.ApplicationService.SeviceModels
{
    using Infinity.Ers.Data;
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class ExaminationModel
    {
        public int ExaminationId { get; set; }
        [Required(ErrorMessage = "Please select an exam category.")]
        public int ExamCategoryId { get; set; }
        [Required(ErrorMessage = "Examination code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and Maximum 6 characters.", MinimumLength = 1)]
        public string ExaminationCode { get; set; }
        [Required(ErrorMessage = "Examination name is required.")]
        [StringLength(250, ErrorMessage = "Examination name minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual ExamCategoryModel ExamCategory { get; set; }
    }
}
