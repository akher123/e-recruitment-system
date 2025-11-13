using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.IdentityServer.Models
{
    public class UserModel
    {
        public string Id { get; set; }

        //[Required(ErrorMessage = "User Name is required")]
        //public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Confirm password doesn't match, Type again !")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Use letters only please")]
        public string FirstName { get; set; }
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Use letters only please")]
        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        public string CultureCode { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed.")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[3-9]{1}\d{8})$", ErrorMessage = "Please enter valid phone number")]
        public string PhoneNumber { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public string CompanyId { get; set; }

        public bool IsVarified { get; set; }
    }
}