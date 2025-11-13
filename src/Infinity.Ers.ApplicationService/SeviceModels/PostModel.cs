using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class PostModel
    {
        public int PostId { get; set; }
        public int GradeId { get; set; }
        [Required(ErrorMessage = "Post code is required.")]
        [StringLength(6, ErrorMessage = "Minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string PostCode { get; set; }
        public int PostSubGroupId { get; set; }
        [Required(ErrorMessage = "Post Name is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PostName { get; set; }
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PostNameBan { get; set; }
        public Nullable<int> SerialCode { get; set; }
        public string Experience { get; set; }
        [Required(ErrorMessage = "Age Limit From is required")]
        [Range(18, 50, ErrorMessage = "Plese enter valid Age.")]
        public int AgeLimitFrom { get; set; }
        [Required(ErrorMessage = "Age limit to is required")]
        [Range(29, 60, ErrorMessage = "Please enter valid age.")]
        public int AgeLimitTo { get; set; }
        [Required(ErrorMessage = "Extended age for quata is required")]
        [Range(0, 5, ErrorMessage = "Plese enter valid data.")]
        public int Quata { get; set; }
        [Required(ErrorMessage = "Extended age for minority quata is required")]
        [Range(0, 5, ErrorMessage = "Plese enter valid data.")]
        public int MinorityQuata { get; set; }
        public string CreateBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual PostSubGroupModel PostSubGroup { get; set; }
        //   public virtual ICollection<PostSubjectModel> PostSubjects { get; set; }
    }
}
