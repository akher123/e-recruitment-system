using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class BasicSeatPlanModel
    {
        public int BasicSeatPlanId { get; set; }
        public int CircularId { get; set; }
        public Nullable<int> CircularDetailId { get; set; }
        public int ExamTypeId { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual CircularModel Circular { get; set; }
        public virtual CircularDetailModel CircularDetail { get; set; }
        public virtual ExamTypeModel ExamType { get; set; }
    }
}
