using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class OrganizationModel
    {
        public int OrganizationId { get; set; }
        [Required(ErrorMessage = "Organization code is requiered.")]
        [StringLength(6, ErrorMessage = "Code minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string OrgCode { get; set; }
        [Required(ErrorMessage = "Organization name is requiered.")]
        [StringLength(250, ErrorMessage = "Organization name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string OrgName { get; set; }
        [Required(ErrorMessage = "Organization address is requiered.")]
        [StringLength(250, ErrorMessage = "Address minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Address { get; set; }
        [DataType(DataType.EmailAddress, ErrorMessage = "Invalid e-mail.")]
        public string Email { get; set; }
        public string Telephone { get; set; }
        [RegularExpression(@"^(?:\+88|01)?\d{11}$", ErrorMessage = "Please enter valid mobile number.")]
        public string Mobile { get; set; }
        public string WebSite { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
