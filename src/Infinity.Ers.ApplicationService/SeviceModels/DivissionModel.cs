
namespace Infinity.Ers.ApplicationService.SeviceModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class DivissionModel
    {
        public int DivissionId { get; set; }
        [Required(ErrorMessage = "Divission Code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum  6 characters.", MinimumLength = 1)]
        public string DivissionCode { get; set; }
        [Required(ErrorMessage = "Divission name is required.")]
        [StringLength(250, ErrorMessage = "Divission name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        public int RegNoFrom { get; set; }
        public int RegNoTo { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedBDate { get; set; }
        public bool IsActive { get; set; }
    }
}
