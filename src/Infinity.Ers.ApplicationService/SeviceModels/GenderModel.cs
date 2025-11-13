

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class GenderModel
    {
        public int GenderId { get; set; }
        [Required(ErrorMessage = "Gender code is requiered.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string GenderCode { get; set; }
        [Required(ErrorMessage = "Gender name is requiered.")]
        [StringLength(250, ErrorMessage = "Gender name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid gender name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Some description is requiered.")]
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]   
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
