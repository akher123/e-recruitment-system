using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class ApprovalDetailModel
    {
        public int ApprovalDetailId { get; set; }
        public int CircularType { get; set; }
        public int CircularId { get; set; }
        public string ProcessCode { get; set; }
        public System.Guid SenderId { get; set; }
        public System.Guid ReceiverId { get; set; }
        public System.DateTime ActionDate { get; set; }
        public string Remarks { get; set; }
    }
}
