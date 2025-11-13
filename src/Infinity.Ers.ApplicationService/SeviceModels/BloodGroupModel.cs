using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class BloodGroupModel
    {
        public int BloodGroupId { get; set; }
        [Required(ErrorMessage = "Blood group code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string BgCode { get; set; }
        [Required(ErrorMessage = "Blood group name is required.")]
        [StringLength(20, ErrorMessage = "Blood group name minimum 1 character and maximum 20 characters.", MinimumLength = 1)]
        public string BgName { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
