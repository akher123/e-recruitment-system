
using Infinity.Ers.Api.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Infinity.Ers.IdentityServer
{
    public class ExternalLoginViewModel
    {
        public string Name { get; set; }

        public string Url { get; set; }

        public string State { get; set; }
    }

    public class ManageInfoViewModel
    {
        public string LocalLoginProvider { get; set; }

        public string Email { get; set; }

        public IEnumerable<UserLoginInfoViewModel> Logins { get; set; }

        public IEnumerable<ExternalLoginViewModel> ExternalLoginProviders { get; set; }
    }

    public class UserInfoViewModel
    {
        public string Email { get; set; }

        public bool HasRegistered { get; set; }

        public string LoginProvider { get; set; }
    }

    public class UserLoginInfoViewModel
    {
        public string LoginProvider { get; set; }

        public string ProviderKey { get; set; }
    }
    public class AddPhoneNumberViewModel
    {
        [Required]
        [Phone]
        public string Number { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [MaxLength(50)]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [System.Web.Mvc.Remote("CheckExistingEmail", "Registration", HttpMethod = "POST", ErrorMessage = "Email already exists")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone Number is required")]
        [Display(Name = "Phone")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [System.Web.Mvc.Remote("CheckExistingPhone", "Registration", HttpMethod = "POST", ErrorMessage = "Phone Number already used!")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[3-9]{1}\d{8})$", ErrorMessage = "Please enter valid phone number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage="Password is required")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        //[RegularExpression(@"^(?=.*[0-9])(?=.*[!@#$%^&*])[0-9a-zA-Z!@#$%^&*0-9]{10,}$", ErrorMessage = "Password should have one numerical and one special character")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
      
        [Required(ErrorMessage = "Select eduction type")]
        public string EducationType { get; set; }
        [Required(ErrorMessage = "Select passing year")]
        public string PassingYear { get; set; }
        [Required(ErrorMessage = "Select eduction board")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed.")]
        public string EducationBoard { get; set; }
        [Required(ErrorMessage = "Roll Number is required")]
        [RegularExpression(@"[0-9]+", ErrorMessage = "0 to 9 number is allowed.")]
        public string RollNumber { get; set; }
        [RegularExpression(@"[0-9]+", ErrorMessage = "0 to 9 number is allowed.")]
        [Required(ErrorMessage = "Registration Number is required")]
        public string RegistrationNumber { get; set; }
        //[Required(ErrorMessage = "First Name is required")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        public string FirstName { get; set; }

        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Please enter valid name.")]
        //[Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }
        [Required]
        public int DobYear { get; set; }
        public int DobDay { get; set; }
        [Required]
        public int DobMonth { get; set; }
        public string ErrorMessage { get; set; }
        [Required]
        //[DataType(DataType.Date)]
       // [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfBirth { get; set; }
        public IEnumerable<SelectListItem> YearSelectListItem
        {
            get
            {
                return new SelectList(GetYears(), "Value", "Text");
            }
        }
        public IEnumerable<SelectListItem> ExaminationSelectListItem
        {
            get
            {
                return new SelectList(GetExaminations(), "Value", "Text");
            }
        }



        public IEnumerable<SelectListItem> BoardSelectListItem
        {
            get
            {
                return new SelectList(GetEducationBoards(), "Value", "Text");
            }
        }
        private List<SelectModel> GetYears()
        {
            int fromYear = PortalConfig.YearFrom;
            int toYear = DateTime.Now.Year;
            List<SelectModel> years = new List<SelectModel>();
            for (int year = fromYear; year <= toYear; year++)
            {
                SelectModel model = new SelectModel();
                model.Text = year.ToString();
                model.Value = year.ToString();
                years.Add(model);
            }
            return years;
        }
        private List<SelectModel> GetExaminations()
        {
            return new List<SelectModel> {
            new SelectModel() { Text="S.S.C",Value="1"},
            new SelectModel() { Text="Dakhil",Value="2"} ,
            new SelectModel() { Text="S.S.C Vocational",Value="3"},
            new SelectModel() { Text="O Level/Cambrige",Value="4"},
            new SelectModel() { Text="S.S.C Equivalent",Value="5"}};
        }

        private List<SelectModel> GetEducationBoards()
        {
            return new List<SelectModel> {
            new SelectModel() { Text="Dhaka",Value="1"},
            new SelectModel() { Text="Comilla",Value="2"} ,
            new SelectModel() { Text="Rajshahi",Value="3"},
            new SelectModel() { Text="Jessore",Value="4"},
            new SelectModel() { Text="Chittagong",Value="5"},
             new SelectModel() { Text="Barisal",Value="6"},
            new SelectModel() { Text="Syllhet",Value="7"} ,
            new SelectModel() { Text="Dinajpur",Value="8"},
            new SelectModel() { Text="Madrasha",Value="9"},
            new SelectModel() { Text="Technical",Value="10"},
            new SelectModel() { Text="Cambridge International IGCE",Value="11"},
            new SelectModel() { Text="EDexcel International",Value="12"}
          };
        }
    }

    public class RegistrationFeeViewModel
    {
        [Required(ErrorMessage = "Please Select Period")]
        public int PeriodId { get; set; }
        [Required(ErrorMessage = "Fees is required")]
        public double Fees { get; set; }
        [Required(ErrorMessage = "Please Select Provider")]
        public int ProviderId { get; set; }
        [Required(ErrorMessage = "Enter Valied Transaction ID")]
        public string TrxId { get; set; }
        [Required(ErrorMessage = "Enter Payment Phone Number")]
        [Display(Name = "Phone")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"(^([+]{1}[8]{2}|0088)?(01){1}[5-9]{1}\d{8})$", ErrorMessage = "Please enter valid phone number")]
        public string PhoneNumber { get; set; }
        public string RegDate { get; set; }
        public string ValidUptoDate { get; set; }
        public Guid UserId { get; set; }
        public bool IsError { get;  set; }
        public string  Message { get; set; }
        public IEnumerable<SelectListItem> PeriodSelectListItem
        {
            get
            {
                return new SelectList(new SelectModel[] { new SelectModel { Value = 2, Text = "Two Year" }, new SelectModel { Value = 3, Text = "Three Year" }, new SelectModel { Value = 5, Text = "Life time" } }, "Value", "Text");
            }
        }

        public IEnumerable<SelectListItem> ProviderSelectListItem
        {

            get
            {
                return new SelectList(new SelectModel[] { new SelectModel { Value = 1, Text = "bKash" }, new SelectModel { Value = 3, Text = "uKash" }, new SelectModel { Value = 2, Text = "Sure Cash" } }, "Value", "Text");
            }
        }


    }
}


