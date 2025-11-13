using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class CadreTypeModel
    {
        public int CadreTypeId { get; set; }
        [Required(ErrorMessage = "Please select a CircularType.")]
        public int CircularTypeId { get; set; }
        [Required(ErrorMessage = "CadreType code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string Code { get; set; }
        [Required(ErrorMessage = "CadreType name is required.")]
        [StringLength(50, ErrorMessage = "CadreType name minimum 4 characters and maximum 50 characters.", MinimumLength = 4)]
        public string Name { get; set; }
        [StringLength(150, ErrorMessage = "Description maximum 150 characters.")]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

    }
}
