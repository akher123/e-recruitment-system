using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class ApplicantModel
    {
        public System.Guid ApplicantId { get; set; }
        public string UserRefId { get; set; }
        [Required(ErrorMessage = "Applicant's name is required.")]
        [StringLength(250, ErrorMessage = "Applicant's name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid name.")]
        public string ApplicantName { get; set; }
        public string ApplicantNameBangla { get; set; }
        public string FatherNameBangla { get; set; }
        public string MotherNameBangla { get; set; }
        [Required(ErrorMessage = "Father's name is required.")]
        [StringLength(250, ErrorMessage = "Father name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid father name.")]
        public string FatherName { get; set; }
        [Required(ErrorMessage = "Mother's name is required.")]
        [StringLength(250, ErrorMessage = "Mother name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid mother name.")]
        public string MotherName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Invalid e-mail id.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^(?:\+88|01)?\d{11}$", ErrorMessage = "Please enter valid mobile number.")]
        public string MobileNumber { get; set; }
        [RegularExpression(@"^(?:\+88|01)?\d{11}$", ErrorMessage = "Please enter valid mobile number.")]
        public string AlterMobileNumber { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Please select gender type.")]
        public int GenderId { get; set; }
        [Required(ErrorMessage = "Please select ethnic group type.")]
        public int EthnicGroupId { get; set; }
        [Required(ErrorMessage = "Please select Handicapped type.")]
        public int HandicappedId { get; set; }
        public int EmployeementTypeId { get; set; }
        [Required(ErrorMessage = "Please select freedom fighter type.")]
        public int FreedomFighterId { get; set; }
        [Required(ErrorMessage = "Please select maritail type.")]
        public int MaritailTypeId { get; set; }
        [Required(ErrorMessage = "Please select country.")]
        public int CountryId { get; set; }
        [StringLength(17, ErrorMessage = "National id minimum 10 characters and maximum 17 characters.", MinimumLength = 10)]
        [RegularExpression(@"^[0-9]{10,17}$", ErrorMessage = "Please enter valid national id.")]
        public string NationalId { get; set; }
        public int ExaminationCentreId { get; set; }
        public long PreAddressId { get; set; }
        public long PerAddressId { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [RegularExpression(@"^\d.+$", ErrorMessage = "Please enter valid height.")]
        [Range(40.0, 85.0, ErrorMessage = "Height should in between 40 to 85 inches.")]
        public double Height { get; set; }
        [RegularExpression(@"^\d.+$", ErrorMessage = "Please enter weight between 30 inches to 150 inches.")]
        //[RegularExpression(@"^\d+\.\d{0,2}$")]
        [Range(30.0, 150.0, ErrorMessage = "Weight should in between 30 to 150 inches.")]
        [Required(ErrorMessage = "Weight is required.")]
        public double Weight { get; set; }
        [RegularExpression(@"^\d.+$", ErrorMessage = "Please enter chest width between 25 inches to 85 inches.")]
        //[RegularExpression(@"^\d+\.\d{0,2}$")]
        [Range(25.0, 85.0,ErrorMessage = "ChestWidth should in between 25 to 85 inches.")]
        [Required(ErrorMessage = "ChestWidth is required.")]
        public double ChestWidth { get; set; }
        [Required(ErrorMessage = "Please select religion.")]
        public int ReligionId { get; set; }
        [Required(ErrorMessage = "Please select blood group.")]
        public int BloodGroupId { get; set; }
        public string ImageUrl { get; set; }
        public string SignatureUrl { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsSameAddress { get; set; }
        [StringLength(150, ErrorMessage = "Spouse name maximum 150 characters.", MinimumLength = 0)]
        [RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid spouse name.")]
        public string SpouseName { get; set; }
        public virtual AddressModel Address { get; set; }
        public virtual AddressModel Address1 { get; set; }
        public virtual BloodGroupModel BloodGroup { get; set; }
        public virtual CountryModel Country { get; set; }
        public virtual EmploymentTypeModel EmploymentType { get; set; }
        public virtual EthnicGroupModel EthnicGroup { get; set; }

        public virtual FreedomFighterModel FreedomFighter { get; set; }
        public virtual GenderModel Gender { get; set; }
        public virtual HandicappedModel Handicapped { get; set; }
        public virtual MaritalTypeModel MaritalType { get; set; }
        public virtual ReligionModel Religion { get; set; }
        public string Age { get; set; }

        public bool IsVarified { get; set; }

    }
}
