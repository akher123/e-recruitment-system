using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class PostSubGroupModel
    {
        public int PostSubGroupId { get; set; }
        public int PostGroupId { get; set; }
        [Required(ErrorMessage = "Cadre/Department code is required.")]
        [StringLength(6, ErrorMessage = "Minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string PsgCode { get; set; }
        [Required(ErrorMessage = "Post Sub Group name is required.")]
        [StringLength(250, ErrorMessage = "Post Sub Group minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PsgName { get; set; }
        [Required(ErrorMessage = "Post Sub Group name bangla is required.")]
        [StringLength(250, ErrorMessage = "Post Sub Group name bangla minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PsgNameBangla { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual PostGroupModel PostGroup { get; set; }
    }
}
