using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
    public class ProviderFactory : IProviderFactory
    {
        public IPaymentGateway GetPaymentResult(int providerId)
        {
            switch (providerId)
            {
                case (int)Provider.Bkash:
                    return new BkashProvider();
                case (int)Provider.SureCash:
                    return new SureCashProvider();
                default:
                    throw new ApplicationException(string.Format("Provider '{0}' cannot be created", (Provider)providerId));
            }
        }

     
    }
}
