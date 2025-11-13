
namespace Infinity.Ers.ApplicationService.SeviceModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class DistrictModel
    {
        public int DistrictId { get; set; }
        [Required(ErrorMessage = "Please select a Divission.")]
        public int DivissionId { get; set; }
        [Required(ErrorMessage = "District Code is required.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string DistrictCode { get; set; }
        [Required(ErrorMessage = "District name is required.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedBDate { get; set; }
        public bool IsActive { get; set; }
        public virtual DivissionModel Divission { get; set; }

    }
}
