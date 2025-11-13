using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class CircularExamCenterModel
    {
        public int CircularExamCenterId { get; set; }
        public int CircularId { get; set; }
        public long CircularDetailId { get; set; }
        [Required(ErrorMessage = "Examination center is required.")]
        public int ExaminationCenterId { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public  ExaminationCenterModel ExaminationCenter { get; set; }
    }
}
