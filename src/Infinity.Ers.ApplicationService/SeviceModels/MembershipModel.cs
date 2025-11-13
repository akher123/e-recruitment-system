using Infinity.Ers.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public partial class MembershipModel
    {
        public int MembershipId { get; set; }
        public System.Guid ApplicantId { get; set; }
        [Required(ErrorMessage ="Please select an onganization")]
        public int OrganizationId { get; set; }
        [Required(ErrorMessage = "Membership name is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Name { get; set; }
        public string MembershipNo { get; set; }
        public System.DateTime StartDate { get; set; }
        [Required(ErrorMessage = "Some description is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Description { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual OrganizationModel Organization { get; set; }
    }
}
