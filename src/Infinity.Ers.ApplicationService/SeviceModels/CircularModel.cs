using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class CircularModel
    {
        public int CircularId { get; set; }
        public int CircularType { get; set; }
        public int MinistryId { get; set; }
        [Required(ErrorMessage = "Circular Title is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string CircularTitle { get; set; }
        [Required(ErrorMessage = "Book Reference Number is required.")]
        [StringLength(250, ErrorMessage = "BookRefNo minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string BookRefNo { get; set; }
        [Required(ErrorMessage = "Circular number is required.")]
        [StringLength(120, ErrorMessage = "CircularNumber minimum 4 characters and maximum 120 characters.", MinimumLength = 4)]
        public string CircularNumber { get; set; }
        [Required(ErrorMessage = "Deadline is required.")]
        [DataType(DataType.Date)]
        public System.DateTime ValidUptoDate { get; set; }
        public System.DateTime CircularDate { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250, ErrorMessage = "Description minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string Remarks { get; set; }
        [Required(ErrorMessage = "Age Estimation Date is required.")]
        [DataType(DataType.Date)]
        public System.DateTime AgeEstimationDate { get; set; }
        public string FileName { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ApprovedTime { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? PublishedTime { get; set; }
        public string PublishedBy { get; set; }
        public string RefId { get; set; }
        public string ProcessCode { get; set; }
        public Nullable<System.Guid> SenderId { get; set; }
        public Nullable<System.Guid> ReceiverId { get; set; }
        public string AppRemarks { get; set; }
        public virtual MinistryModel Ministry { get; set; }

        public bool IsReadOnly { get; set; }

    }
}
