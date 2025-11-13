using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class EducationQualificationModel
    {
        public long EducationQualificationId { get; set; }
        public System.Guid ApplicantId { get; set; }
        [Required(ErrorMessage = "Please select exam title.")]
        public int ExamCategoryId { get; set; }
        [Required(ErrorMessage = "Please select examination.")]
        public int ExaminationId { get; set; }
        [Required(ErrorMessage = "Please select board.")]
        public int BoardId { get; set; }
        [Required(ErrorMessage = "Please select subject.")]
        public int Subjectid { get; set; }
        [Required(ErrorMessage = "Roll number is required.")]
        [StringLength(16, ErrorMessage = "Please enter valid roll number.", MinimumLength = 4)]
        [RegularExpression("^[a-zA-Z0-9-_]+$", ErrorMessage = "Please enter valid roll number.")]
        public string Roll { get; set; }
        [Required(ErrorMessage = "Registration number is required.")]
        [StringLength(16, ErrorMessage = "Please enter valid registration number.", MinimumLength = 4)]
        [RegularExpression("^[a-zA-Z0-9-_]+$", ErrorMessage = "Please enter valid registration number.")]
        public string RegNo { get; set; }
        [Required(ErrorMessage = "Please select result.")]
        public int ResultId { get; set; }
        [Range(0.0,5.0, ErrorMessage = "Plese enter valid GPA.")]
        public double Gpa { get; set; }
        [Required(ErrorMessage = "Please select passing year.")]
        public string PassingYear { get; set; }
        public string CourseDuration { get; set; }
        [RegularExpression(@"^[a-zA-Z'.,\s-]{5,60}", ErrorMessage = "Please enter valid institute name")]
        public string OtherInstituteName { get; set; }
        [RegularExpression(@"^[a-zA-Z'.,\s-]{5,60}", ErrorMessage = "Please Enter valid subject name")]
        public string OtherSubjectName { get; set; }
        [Required(ErrorMessage = "Result publish date is required")]
        public System.DateTime ResultPublishDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ResultText { get; set; }
        public bool IsVarified { get; set; }
        public string QResultCode { get; set; }

        public  ApplicantModel Applicant { get; set; }
        public  BoardModel Board { get; set; }
        public  ExamCategoryModel ExamCategory { get; set; }
        public  ExaminationModel Examination { get; set; }
        public  SubjectModel Subject { get; set; }
        public ResultModel Result { get; set; }
    }
}
