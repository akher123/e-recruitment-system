using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class CountryModel
    {

        public int CountryId { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(150, ErrorMessage = "Name minimum 4 characters and maximum 150 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        public string Nationality { get; set; }
        [Required(ErrorMessage = "Country code is required.")]
        [StringLength(10, ErrorMessage = "Code minimum 1 character and maximum 10 characters.", MinimumLength = 1)]
        public string CountryCode { get; set; }
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifedDate { get; set; }
        public bool IsActive { get; set; }

    }
}
