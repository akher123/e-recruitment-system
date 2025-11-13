using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class AddressModel
    {
        public long AddressId { get; set; }
        public string AddressDetail { get; set; }
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Care of- Please enter valid name.")]
        public string CareOf { get; set; }
        [Required(ErrorMessage = "Please enter post office name.")]
        [StringLength(150, ErrorMessage = "Post office name minimum 3 characters and maximum 150 characters.", MinimumLength = 3)]
        [RegularExpression(@"^[ A-Za-z0-9_@./#&+-]*$", ErrorMessage = "Please enter valid post office Name.")]
        public string PostOfficeName { get; set; }
        [StringLength(8, ErrorMessage = "PostCode with maximum length 8")]
        [RegularExpression("([0-9 .&$'-]+)", ErrorMessage = "Please enter valid post code.")]
        public string PostCode { get; set; }
        [Required(ErrorMessage = "Post select district.")]
        public int DistrictId { get; set; }
        [Required(ErrorMessage = "Post select upazila.")]
        public int UpazillaId { get; set; }
        public string OtherUpazilla { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public  DistrictModel District { get; set; }
        public  UpazillaModel Upazilla { get; set; }
    }
}
