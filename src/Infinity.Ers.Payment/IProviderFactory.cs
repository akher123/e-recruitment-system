using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
   public interface IProviderFactory
    {
        IPaymentGateway GetPaymentResult(int providerId);
    }
}
