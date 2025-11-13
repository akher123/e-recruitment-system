using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class EmployeeModel
    {
        public System.Guid EmployeeId { get; set; }
        [Required(ErrorMessage = "CardId is required.")]
        public string CardId { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(250, ErrorMessage = "Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        //[RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[5-9]{1}\d{8})$", ErrorMessage = "Please enter valid phone number")]
        public string Phone { get; set; }
        [Required]
        [MaxLength(25)]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[5-9]{1}\d{8})$", ErrorMessage = "Please enter valid contact number")]
        public string FamilyContact { get; set; }
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[5-9]{1}\d{8})$", ErrorMessage = "Please enter valid contact number")]
        public string OfficePhone { get; set; }
        [Required(ErrorMessage = "Father Name is required.")]
        [StringLength(250, ErrorMessage = "Father Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid name.")]
        public string FatherName { get; set; }
        [Required(ErrorMessage = "Mother Name is required.")]
        [StringLength(250, ErrorMessage = "Mother Name minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z\s-.]+$", ErrorMessage = "Please enter valid name.")]
        public string MotherName { get; set; }
        [Required(ErrorMessage = "Present Address is required.")]
        [StringLength(250, ErrorMessage = "Present Address minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PresentAddress { get; set; }
        [Required(ErrorMessage = "Permanent Address is required.")]
        [StringLength(250, ErrorMessage = "Permanent Address minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PermanentAddress { get; set; }
        public System.DateTime JoiningDate { get; set; }
        [Required(ErrorMessage = "National Id is required.")]
        [StringLength(17, ErrorMessage = "National id minimum 10 characters and maximum 17 characters.", MinimumLength = 10)]
        [RegularExpression(@"^[0-9]{10,17}$", ErrorMessage = "Please enter valid national id.")]
        public string NID { get; set; }
        public int ReligionId { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        public int GenderId { get; set; }
        public string OfficeCardNo { get; set; }
        public string SignatureUrl { get; set; }
        public string ImageUrl { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public bool IsApporved { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public string Age { get; set; }
        public string EmployeeRefId { get; set; }
        public virtual DepartmentModel Department { get; set; }
        public virtual DesignationModel Designation { get; set; }
        public virtual GenderModel Gender { get; set; }
        public virtual ReligionModel Religion { get; set; }
    }
}
