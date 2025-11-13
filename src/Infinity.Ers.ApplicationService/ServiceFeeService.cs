using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ServiceFeeService: IServiceFeeService
    {
        private readonly IProviderFactory providerFactory;
        private readonly IErsBaseRepository<ServiceFee> serviceFeeRepository;
        private readonly IErsBaseRepository<RegistrationFee> regFeeRepository;
        private readonly IErsBaseRepository<PaymentProvider> paymentProviderRepository;
        private readonly IActionLogService actionLogService;
        public ServiceFeeService(IActionLogService actionLogService,IProviderFactory providerFactory,IErsBaseRepository<ServiceFee> serviceFeeRepository, IErsBaseRepository<RegistrationFee> regFeeRepository, IErsBaseRepository<PaymentProvider> paymentProviderRepository)
        {
            this.serviceFeeRepository = serviceFeeRepository;
            this.regFeeRepository = regFeeRepository;
            this.paymentProviderRepository = paymentProviderRepository;
            this.providerFactory = providerFactory;
            this.actionLogService = actionLogService;
        }

        public async Task<bool> DeleteServiceFee(int serviceFeeId)
        {
            if (serviceFeeId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            ServiceFee sfee = await serviceFeeRepository.FindOneAsync(x => x.ServiceFeeId == serviceFeeId);
            sfee.IsActive = false;
            if (sfee == null)
            {
                throw new InfinityNotFoundException("Service fee not found!");
            }
            else
            {
                 return await serviceFeeRepository.SaveAsync(sfee)>0;
            }
        }

        public async Task<ServiceFeeModel> GetServiceFee(int serviceFeeId)
        {
            if (serviceFeeId <= 0)
            {
                return new ServiceFeeModel();
            }
            ServiceFee sfee = await serviceFeeRepository.FindOneAsync(x => x.ServiceFeeId == serviceFeeId);

            if (sfee == null)
            {
                throw new InfinityNotFoundException("Service Fee not found!");
            }
            ServiceFeeModel model = ObjectConverter<ServiceFee, ServiceFeeModel>.Convert(sfee);
            return model;
        }

        public async Task<double> GetServiceFeeByPeriod(int period)
        {
            ServiceFee sfee=await serviceFeeRepository.FindOneAsync(x => x.IsActive && x.Period == period);
            double totalFees = 0;
            if (sfee != null)
            {
                totalFees = sfee.CommunicationFee + sfee.RegFee + sfee.GateWayFee;
            }
            return totalFees;
        }

        public List<ServiceFeeModel> GetServiceFees(int ps, int pn, string qs, out int total)
        {
            IQueryable<ServiceFee> sfees = serviceFeeRepository
            .Where(x => x.IsActive);
             total = sfees.Count();
            sfees = sfees.OrderBy(x => x.Period).Skip((pn - 1) * ps).Take(ps);
            List<ServiceFeeModel> models = ObjectConverter<ServiceFee, ServiceFeeModel>.ConvertList(sfees.ToList()).ToList();
            return models;
        }

        public async Task<bool> SaveRegFee(RegistrationFeeModel model)
        {
           
            bool isExist = regFeeRepository.Exists(x => x.TrxId == model.TrxId&&x.ProviderId==model.ProviderId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Transaction ID :" + model.TrxId + " already used !!");
            }
            PaymentProvider paymentProvider = await paymentProviderRepository.FindOneAsync(x => x.ProviderCode == model.ProviderId);
            if (paymentProvider == null)
            {
                throw new InfinityInvalidDataException("Invalid Provider!");
            }

            IPaymentGateway paymentGateway = providerFactory.GetPaymentResult(paymentProvider.ProviderCode);

            PaymentResult paymentResult = await paymentGateway.MakePaymentResult(model.TrxId, model.PhoneNumber);
            if (paymentResult.Status == "FAILED")
            {
                throw new InfinityNotFoundException(paymentResult.Description);
            }
            if (model.Fees <= paymentResult.Amount)
            {
             
                model.RegDate = DateTime.Now;
                model.ValidUptoDate = DateTime.Now.AddYears(model.PeriodId);
                RegistrationFee fees = ObjectConverter<RegistrationFeeModel, RegistrationFee>.Convert(model);
                bool result= await regFeeRepository.SaveAsync(fees) > 0;
                if (!result)
                {
                    throw new InfinityInvalidDataException("Registration fee not save!");
                }
                return result;
            }
            else
            {
                throw new InfinityNotFoundException("Invalid Transaction !");
            }
        }

        public async Task<ServiceFeeModel> SaveServiceFee(int id, ServiceFeeModel model)
        {
            bool isExist = await serviceFeeRepository.ExistsAsync(x =>x.IsActive&&x.Period==model.Period && x.ServiceFeeId != model.ServiceFeeId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Service Fee  already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Service data data missing!");
            }
            ServiceFee sfee = ObjectConverter<ServiceFeeModel, ServiceFee>.Convert(model);
            if (id > 0)
            {
                sfee = await serviceFeeRepository.FindOneAsync(x => x.ServiceFeeId == id);
                if (sfee == null)
                {
                    throw new InfinityNotFoundException("Service fee not found!");
                }
                sfee.ModifiedDate = DateTime.Now;
                sfee.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                sfee.CreatedBy = model.CreatedBy;
                sfee.CreatedDate = DateTime.Now;
                sfee.ModifiedDate = DateTime.Now;
                sfee.ModifiedBy = model.CreatedBy;
                sfee.IsActive = true;
            }
            sfee.RegFee = model.RegFee;
            sfee.CommunicationFee = model.CommunicationFee;
            sfee.GateWayFee = model.GateWayFee;
            sfee.Period = model.Period;
            await serviceFeeRepository.SaveAsync(sfee);
            model.ServiceFeeId = sfee.ServiceFeeId;
            return model;
        }
    }
}
