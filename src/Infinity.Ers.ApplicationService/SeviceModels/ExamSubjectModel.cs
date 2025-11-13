using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
  public  class ExamSubjectModel
    {
        public int ExamSubjectId { get; set; }
        [Required(ErrorMessage = "Please select an examination.")]
        public int ExaminationId { get; set; }
        [Required(ErrorMessage = "Please select a Subject.")]
        public int SubjectId { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual ExaminationModel Examination { get; set; }
        public virtual SubjectModel Subject { get; set; }
    }
}
