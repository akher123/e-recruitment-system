using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class ServiceFeeModel
    {

        public int ServiceFeeId { get; set; }
        [Required(ErrorMessage ="Registration fee missing")]
        public double RegFee { get; set; }
        [Required(ErrorMessage = "Communication fee missing")]
        public double CommunicationFee { get; set; }
        [Required(ErrorMessage = "Gateway fee missing")]
        public double GateWayFee { get; set; }
        public int Period { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public System.DateTime ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
