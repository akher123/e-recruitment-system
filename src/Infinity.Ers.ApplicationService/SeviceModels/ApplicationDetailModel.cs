using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class ApplicationDetailModel
    {
        public long ApplicatoinDetailId { get; set; }
        public long ApplicationId { get; set; }
        public int CircularDetailId { get; set; }
        public string PostName { get; set; }
        public int SerialNo { get; set; }

    }
}
