using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class TrainingModel
    {
        public int TrainingId { get; set; }
        public System.Guid ApplicantId { get; set; }
        [Required(ErrorMessage = "Training title is required.")]
        [StringLength(300, ErrorMessage = "Minimum 4 characters and maximum 300 characters.", MinimumLength = 4)]
        public string TrainingTitle { get; set; }
        [StringLength(300, ErrorMessage = "Minimum 4 characters and maximum 300 characters.", MinimumLength = 4)]
        public string TopicsCovered { get; set; }
        [Required(ErrorMessage = "Institute name is required.")]
        [StringLength(300, ErrorMessage = "Minimum 4 characters and maximum 300 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid department.")]
        public string Institute { get; set; }
        [StringLength(300, ErrorMessage = "Minimum 4 characters and maximum 300 characters.", MinimumLength = 4)]
        public string Address { get; set; }
        [Required(ErrorMessage = "Trainging year is required.")]
        [StringLength(4, ErrorMessage = "Must be 4 characters.", MinimumLength = 4)]
        public string TraingingYear { get; set; }
        //[Required(ErrorMessage = "Country name is required.")]
        //[StringLength(300, ErrorMessage = "Minimum 4 characters and maximum 300 characters.", MinimumLength = 4)]
        //public string Country { get; set; }
        [Required(ErrorMessage = "Duration is required.")]
        [Range(1,500)]
        public int Duration { get; set; }
        [Required(ErrorMessage = "Duration type is required.")]
        public string DurationType { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
