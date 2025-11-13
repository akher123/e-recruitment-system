using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class PaymentProviderService : IPaymentProviderService
    {
        private readonly ErsBaseRepository<PaymentProvider> _paymentProviderRepository;
        public PaymentProviderService(ErsBaseRepository<PaymentProvider> paymentProviderRepository)
        {
            _paymentProviderRepository = paymentProviderRepository;
        }

        public List<PaymentProviderModel> GetPaymentProviders()
        {
            List<PaymentProvider> PaymentProviders= _paymentProviderRepository.FilterWithInclude(x => x.IsActive).ToList();
            List<PaymentProviderModel> models = ObjectConverter<PaymentProvider, PaymentProviderModel>.ConvertList(PaymentProviders.ToList()).ToList();
            return models;
        }

        public async Task<PaymentProviderModel> GetPaymentProvider(int paymentProviderId)
        {
            if (paymentProviderId <= 0)
            {
                throw new InfinityNotFoundException("Somethinng went wrong!");
            }
            PaymentProvider paymentProvider = await _paymentProviderRepository.FindOneAsync(x => x.PaymentProviderId == paymentProviderId);

            if (paymentProvider == null)
            {
                throw new InfinityNotFoundException("Payment Provider not found!");
            }
            PaymentProviderModel model = ObjectConverter<PaymentProvider, PaymentProviderModel>.Convert(paymentProvider);
            return model;
        }

        public List<SelectModel> GetPaymentProviderSelectModels()
        {
            List<PaymentProvider> models = _paymentProviderRepository.Where(x=>x.IsActive).ToList();
            return models.Select(x => new SelectModel { Text = x.Name, Value = x.PaymentProviderId }).ToList();
        }

        public object GetNonCadreUnpaidApplicaitonByApplicationId(long applicationId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _paymentProviderRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreUnpaidApplicationByApplicationId '{0}',{1}", userId, applicationId));
                return dataTable.ToJson().FirstOrDefault();
            }
        }


        public object UnpaidCadreApplicaitonByApplicationId(long applicationId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _paymentProviderRepository.ExecWithSqlQuery(String.Format("exec spGetCadreUnpaidApplicationByApplicationId '{0}',{1}", userId, applicationId));
                return dataTable.ToJson().FirstOrDefault();
            }
        }
        
    }

}
