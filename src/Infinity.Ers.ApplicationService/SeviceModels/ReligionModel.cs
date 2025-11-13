using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class ReligionModel
    {
        public int ReligionId { get; set; }
        [Required(ErrorMessage = "Religion name is required.")]
        [StringLength(150, ErrorMessage = "Name minimum 4 characters and maximum 150 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid religion name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Religion code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 3 characters.", MinimumLength = 1)]
        public string Code { get; set; }
        [Required(ErrorMessage = "Some description is required.")]
        [StringLength(150, ErrorMessage = "Description minimum 4 characters and maximum 150 characters.", MinimumLength = 4)]
        public string Description { get; set; }
    }
}
