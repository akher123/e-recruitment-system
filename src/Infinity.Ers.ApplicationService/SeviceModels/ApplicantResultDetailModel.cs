using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class ApplicantResultDetailModel
    {
        public long ApplicantResultDetailId { get; set; }
        public int ApplicantResultId { get; set; }
        public System.Guid ApplicantId { get; set; }
        public long ApplicationId { get; set; }
        public double MarkObtained { get; set; }
        public string ResultCode { get; set; }
        public int MeriteSl { get; set; }

        public virtual ApplicantResultModel ApplicantResult { get; set; }
    }
}
