using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class SeatPlanDetailModel
    {
        public long SeatPlanDetailId { get; set; }
        public int BasicSeatPlanId { get; set; }
        public int DivisionId { get; set; }
        public int DistrictId { get; set; }
        public int UpazilaId { get; set; }
        public long ExamInstituteId { get; set; }
        public int RegNoFrom { get; set; }
        public int RegNoTo { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual BasicSeatPlanModel BasicSeatPlan { get; set; }
        public virtual DistrictModel District { get; set; }
        public virtual ExaminationCenterModel ExaminationCenter { get; set; }
        public virtual ExamInstituteModel ExamInstitute { get; set; }
        public virtual UpazillaModel Upazilla { get; set; }

    }
}
