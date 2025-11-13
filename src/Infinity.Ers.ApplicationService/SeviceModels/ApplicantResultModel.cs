using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class ApplicantResultModel
    {
        public int ApplicantResultId { get; set; }
        public int CircularId { get; set; }
        public int ExamTypeId { get; set; }
        public Nullable<int> CircularDetailId { get; set; }
        public double TotalMark { get; set; }
        public double PassMark { get; set; }
        public string FilePath { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public virtual CircularModel Circular { get; set; }
        public virtual CircularDetailModel CircularDetail { get; set; }
        public virtual ExamTypeModel ExamType { get; set; }
        public virtual ICollection<ApplicantResultDetailModel> ApplicantResultDetails { get; set; }
    }
}
