using System;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class SubjectModel
    {
        public int SubjectId { get; set; }
        [Required(ErrorMessage = "Subject code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string SubjectCode { get; set; }
        [Required(ErrorMessage = "Written subject code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string WrittenSubjectCode { get; set; }
        [Required(ErrorMessage = "Subject name is required.")]
        [StringLength(250, ErrorMessage = "Subject name minimum 4 characters and maximum 200 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.()]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Some description is required.")]
        [StringLength(200, ErrorMessage = "Description minimum 4 characters and maximum 200 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        
    }
}
