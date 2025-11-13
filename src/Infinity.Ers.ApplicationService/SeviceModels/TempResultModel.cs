using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class TempResultModel
    {
        public long TempResultId { get; set; }
        public int ApplicantResultId { get; set; }
        public System.Guid ApplicantId { get; set; }
        public long RegNo { get; set; }
        public string ResultText { get; set; }
        public int MeritSl { get; set; }
    }
}
