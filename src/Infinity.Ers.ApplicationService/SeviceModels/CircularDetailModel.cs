using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class CircularDetailModel
    {
        public int CircularDetailId { get; set; }
        public int CircularId { get; set; }
        public int PostId { get; set; }
        //[Required(ErrorMessage = "Reference Number is required.")]
        //[StringLength(250, ErrorMessage = "Minimum 4 characters and Maximum 250 characters.", MinimumLength = 4)]
        public string RefNo { get; set; }
        //[Required(ErrorMessage = "Number of Post is required")]
        //[Range(1, 20000, ErrorMessage = "Plese enter valid Number of Post.")]
        public int NumberOfPost { get; set; }
        public string SalaryScale { get; set; }
        //[Required(ErrorMessage = "Age limit from is required")]
        //[Range(18, 50, ErrorMessage = "Plese enter valid age.")]
        public int AgeLimitFrom { get; set; }
        //[Required(ErrorMessage = "Age limit to is required")]
        //[Range(30, 60, ErrorMessage = "Plese enter valid age.")]
        public int AgeLimitTo { get; set; }
        //[Required(ErrorMessage = "Extended age for quata is required")]
        //[Range(2, 5, ErrorMessage = "Plese enter valid data.")]
        public int Quata { get; set; }
        //[Required(ErrorMessage = "Extended age for minority quata is required")]
        //[Range(2, 5, ErrorMessage = "Plese enter valid data.")]
        public int MinorityQuata { get; set; }
        //[Required(ErrorMessage = "General Fees is required")]
        //[Range(500, 1000, ErrorMessage = "Plese enter valid Fees.")]
        public double GeneralFee { get; set; }
        //[Required(ErrorMessage = "Special Fees is required")]
        //[Range(100, 500, ErrorMessage = "Plese enter valid data.")]
        public double SpecialFee { get; set; }
        [Required(ErrorMessage = "Some description is required")]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual CircularModel Circular { get; set; }
        public virtual PostModel Post { get; set; }
    }
}
