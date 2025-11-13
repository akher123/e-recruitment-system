using System;


namespace Infinity.Ers.IdentityServer.Models
{
    public class ApplicantModel : UserModel
    {
        public string EducationType { get; set; }
        public string PassingYear { get; set; }
        public string EducationBoard { get; set; }
        public string RollNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsVarified { get; set; }
    }
}