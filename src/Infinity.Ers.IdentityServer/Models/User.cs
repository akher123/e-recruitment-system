using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.IdentityServer
{ 
    public class User : IdentityUser
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        public bool IsActive { get; set; }

        [Required]
        [MaxLength(10)]
        public string CultureCode { get; set; }

        [MaxLength(36)]
        public string CompanyId { get; set; }
        public string EducationType { get; set; }
        public string PassingYear { get; set; }
        public string EducationBoard { get; set; }
        public string RollNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsVarified { get; set; }
    }
}