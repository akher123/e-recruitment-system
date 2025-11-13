using System;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
    public class BkashProvider : IPaymentGateway
    {
       
        public Task<PaymentResult> MakePaymentResult(string trxID, string phone)
        {
            throw new NotImplementedException();
        }
    }
}
