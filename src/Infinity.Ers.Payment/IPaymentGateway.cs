using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
   public  interface IPaymentGateway
    {
        Task<PaymentResult> MakePaymentResult(string trxID,string phone);
    }
}
