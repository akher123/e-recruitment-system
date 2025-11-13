using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Infinity.Ers
{
   public class RegistrationFeeModel
    {
        public long RegistrationFeeId { get; set; }
        public System.Guid UserId { get; set; }
        public int PeriodId { get; set; }

        public double Fees { get; set; }
        public int ProviderId { get; set; }
        public string TrxId { get; set; }
        public string PhoneNumber { get; set; }
        public System.DateTime RegDate { get; set; }
        public System.DateTime ValidUptoDate { get; set; }


    }
}
