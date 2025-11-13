
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class UpazillaModel
    {
        public int UpazillaId { get; set; }
        [Required(ErrorMessage = "Please select a district.")]
        public int DistrictId { get; set; }
        [Required(ErrorMessage = "Upazilla code is requiered.")]
        [StringLength(6, ErrorMessage = "Code inimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string UpazillaCode { get; set; }
        [Required(ErrorMessage = "Upazilla name is requiered.")]
        [StringLength(250, ErrorMessage = "Upazilla name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Some description is requiered.")]
        [StringLength(200, ErrorMessage = "Description minimum 4 characters and maximum 200 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual DistrictModel District { get; set; }
    }
}
