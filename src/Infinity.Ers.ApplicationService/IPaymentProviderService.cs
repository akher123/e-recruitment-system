using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;

namespace Infinity.Ers.ApplicationService
{
    public interface IPaymentProviderService
    {
        List<PaymentProviderModel> GetPaymentProviders();
        Task<PaymentProviderModel> GetPaymentProvider(int paymentProviderId);
        List<SelectModel> GetPaymentProviderSelectModels();
        object GetNonCadreUnpaidApplicaitonByApplicationId(long applicationId);
        object UnpaidCadreApplicaitonByApplicationId(long applicationId);
    }
}
