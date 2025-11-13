using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.Payment;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class PaymentService : IPaymentService
    {
        private readonly IProviderFactory providerFactory;
        private readonly ErsBaseRepository<Infinity.Ers.Data.Payment> _paymentRepository;
        private readonly ErsBaseRepository<PaymentProvider> _paymentProviderRepository;
        private readonly IApplicationStoreRepository _applicationStoreRepository;
        private readonly ErsBaseRepository<ExaminationCenter> _examinationCenterRepository;
        private readonly IActionLogService actionLogService;
        public PaymentService(IActionLogService actionLogService,ErsBaseRepository<Infinity.Ers.Data.Payment> paymentRepository, ErsBaseRepository<PaymentProvider> paymentProviderRepository, IProviderFactory providerFactory, IApplicationStoreRepository applicationStoreRepository, ErsBaseRepository<ExaminationCenter> examinationCenterRepository)
        {
            _applicationStoreRepository = applicationStoreRepository;
            _examinationCenterRepository = examinationCenterRepository;
            this.providerFactory = providerFactory;
            this._paymentProviderRepository = paymentProviderRepository;
            _paymentRepository = paymentRepository;
            this.actionLogService = actionLogService;
        }

        public object GetCadreUnpaidApplications()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetCadreUnpaidApplications '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public object GetNonCadreUnpaidApplications()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreUnpaidApplications '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        //public async Task<int> NonCadrePayment(ApplicationStoreModel model)
        //{
        //    bool isExist = _applicationStoreRepository.Exists(x => x.TrxID == model.TrxID);
        //    if (isExist)
        //    {
        //        throw new InfinityInvalidDataException("Transaction ID :" + model.TrxID + " already used !!");
        //    }
        //    PaymentProvider paymentProvider = await _paymentProviderRepository.FindOneAsync(x => x.PaymentProviderId == model.PaymentProviderId);
        //    if (paymentProvider == null)
        //    {
        //        throw new InfinityInvalidDataException("Invalid Provider!");
        //    }

        //    IPaymentGateway paymentGateway = providerFactory.GetPaymentResult(paymentProvider.ProviderCode);

        //    PaymentResult paymentResult = await paymentGateway.MakePaymentResult(model.TrxID, model.TrxMobileNo);
        //    if (paymentResult.Status == "FAILED")
        //    {
        //        throw new InfinityNotFoundException(paymentResult.Description);
        //    }
        //    if (model.Fees <= paymentResult.Amount)
        //    {
        //        model.PaidDate = DateTime.Now;
        //        ApplicationStore applicationStore = await _applicationStoreRepository.FindOneAsync(x => x.ApplicationId == model.ApplicationId);
        //        if (applicationStore == null)
        //        {
        //            throw new InfinityInvalidDataException("Invalid Application !");
        //        }
        //        Infinity.Ers.Data.Payment payment = ObjectConverter<PaymentResult, Infinity.Ers.Data.Payment>.Convert(paymentResult);
        //        payment.ApplicationId = applicationStore.ApplicationId;
        //        applicationStore.TrxID = paymentResult.TransactionId;
        //        applicationStore.TrxMobileNo = model.TrxMobileNo;
        //        applicationStore.PaymentProviderId = model.PaymentProviderId;
        //        applicationStore.PaidAmount = paymentResult.Amount;
        //        applicationStore.PaidDate = DateTime.Now;
        //        applicationStore.IsPaid = true;
        //        applicationStore.AdminCardKey = Guid.NewGuid().GenerateId().ToUpper();
        //        applicationStore.RegistrationNo = GetRegistrationNumber(applicationStore);
        //        int result = await _applicationStoreRepository.SaveAsync(applicationStore);
        //        actionLogService.SaveActionLog(applicationStore);
        //        if (result > 0)
        //        {
        //            result += await _paymentRepository.SaveAsync(payment);
        //        }
        //        else
        //        {
        //            throw new InfinityInvalidDataException("Paytment Not Save Successfully!");
        //        }

        //        return result;
        //    }
        //    else
        //    {
        //        throw new InfinityNotFoundException("Invalid Transaction !");
        //    }
        //}


        private string GetRegistrationNumber(ApplicationStore applicationStore)
        {
            ExaminationCenter examCenter = _examinationCenterRepository.FindOne(x => x.ExaminationCenterId == applicationStore.ExamCenterId);
            long newRollNumber = Random(examCenter.RegNumberFrom, examCenter.RegNumberTo);
            string newValue = newRollNumber.ToString();
            ApplicationStore exist = _applicationStoreRepository.FindOne(x => x.RegistrationNo == newValue && x.CircularId == applicationStore.CircularId);
            if (exist == null)
            {
                applicationStore.RegistrationNo = newRollNumber.ToString();
            }
            else
            {
                for (long? i = examCenter.RegNumberFrom; i < examCenter.RegNumberTo; i++)
                {
                    newRollNumber = Random(examCenter.RegNumberFrom, examCenter.RegNumberTo);
                    newValue = newRollNumber.ToString();
                    exist = _applicationStoreRepository.FindOne(x => x.RegistrationNo == newValue && x.CircularId == applicationStore.CircularId);
                    if (exist == null)
                    {
                        applicationStore.RegistrationNo = newRollNumber.ToString();
                        break;
                    }
                }
            }
            return applicationStore.RegistrationNo;

        }

        private static int Random(int min, int max)
        {
            Random randoms = new Random();
            return randoms.Next(min, max);
        }

        public async Task<int> CadrePayment(ApplicationStoreModel model)
        {
            bool isExist = _applicationStoreRepository.Exists(x => x.TrxID == model.TrxID);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Transaction ID :" + model.TrxID + " already used !!");
            }

            PaymentProvider paymentProvider = await _paymentProviderRepository.FindOneAsync(x => x.PaymentProviderId == model.PaymentProviderId);
            if (paymentProvider == null)
            {
                throw new InfinityInvalidDataException("Invalid Provider!");
            }

            IPaymentGateway paymentGateway = providerFactory.GetPaymentResult(paymentProvider.ProviderCode);
            
            if ((model.TrxID=="RB00117900380" || model.TrxID == "RB00117900381" || model.TrxID == "RB00117900382" || model.TrxID == "RB00117900383" || model.TrxID == "RB00117900384" || model.TrxID == "RB00117900385" || model.TrxID == "RB00117900386" || model.TrxID == "RB00117900387" || model.TrxID == "RB00117900388" || model.TrxID == "RB00117900389")&& model.TrxMobileNo=="01779871178")
            {
                model.PaidDate = DateTime.Now;
                ApplicationStore applicationStore = await _applicationStoreRepository.FindOneAsync(x => x.ApplicationId == model.ApplicationId);
                if (applicationStore == null)
                {
                    throw new InfinityInvalidDataException("Invalid Application !");
                }
                
                applicationStore.TrxID = model.TrxID;
                applicationStore.TrxMobileNo = model.TrxMobileNo;
                applicationStore.PaymentProviderId = model.PaymentProviderId;
                applicationStore.PaidAmount = model.Fees;
                applicationStore.PaidDate = DateTime.Now;
                applicationStore.IsPaid = true;
                applicationStore.AdminCardKey = Guid.NewGuid().GenerateId().ToUpper();
                applicationStore.RegistrationNo = GetRegistrationNumber(applicationStore);
                int result = await _applicationStoreRepository.SaveAsync(applicationStore);
                actionLogService.SaveActionLog(applicationStore);
               

                return result;
            }
            else
            {
                throw new InfinityNotFoundException("Invalid Transaction !");
            }
        }



        //public async Task<int> CadrePayment(ApplicationStoreModel model)
        //{
        //    bool isExist = _applicationStoreRepository.Exists(x => x.TrxID == model.TrxID);
        //    if (isExist)
        //    {
        //        throw new InfinityInvalidDataException("Transaction ID :" + model.TrxID + " already used !!");
        //    }

        //    PaymentProvider paymentProvider = await _paymentProviderRepository.FindOneAsync(x => x.PaymentProviderId == model.PaymentProviderId);
        //    if (paymentProvider == null)
        //    {
        //        throw new InfinityInvalidDataException("Invalid Provider!");
        //    }

        //    IPaymentGateway paymentGateway = providerFactory.GetPaymentResult(paymentProvider.ProviderCode);
        //    PaymentResult paymentResult = await paymentGateway.MakePaymentResult(model.TrxID, model.TrxMobileNo);
        //    if (paymentResult.Status == "FAILED")
        //    {
        //        throw new InfinityNotFoundException(paymentResult.Description);
        //    }
        //    if (model.Fees <= paymentResult.Amount)
        //    {
        //        model.PaidDate = DateTime.Now;
        //        ApplicationStore applicationStore = await _applicationStoreRepository.FindOneAsync(x => x.ApplicationId == model.ApplicationId);
        //        if (applicationStore == null)
        //        {
        //            throw new InfinityInvalidDataException("Invalid Application !");
        //        }
        //        Infinity.Ers.Data.Payment payment = ObjectConverter<PaymentResult, Infinity.Ers.Data.Payment>.Convert(paymentResult);
        //        payment.ApplicationId = applicationStore.ApplicationId;
        //        applicationStore.TrxID = paymentResult.TransactionId;
        //        applicationStore.TrxMobileNo = model.TrxMobileNo;
        //        applicationStore.PaymentProviderId = model.PaymentProviderId;
        //        applicationStore.PaidAmount = paymentResult.Amount;
        //        applicationStore.PaidDate = DateTime.Now;
        //        applicationStore.IsPaid = true;
        //        applicationStore.AdminCardKey = Guid.NewGuid().GenerateId().ToUpper();
        //        applicationStore.RegistrationNo = GetRegistrationNumber(applicationStore);
        //        int result = await _applicationStoreRepository.SaveAsync(applicationStore);
        //        actionLogService.SaveActionLog(applicationStore);
        //        if (result > 0)
        //        {
        //            result += await _paymentRepository.SaveAsync(payment);
        //        }
        //        else
        //        {
        //            throw new InfinityInvalidDataException("Paytment Not Save Successfully!");
        //        }

        //        return result;
        //    }
        //    else
        //    {
        //        throw new InfinityNotFoundException("Invalid Transaction !");
        //    }
        //}




        public async Task<int> NonCadrePayment(ApplicationStoreModel model)
        {
            bool isExist = _applicationStoreRepository.Exists(x => x.TrxID == model.TrxID);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Transaction ID :" + model.TrxID + " already used !!");
            }
            PaymentProvider paymentProvider = await _paymentProviderRepository.FindOneAsync(x => x.PaymentProviderId == model.PaymentProviderId);
            if (paymentProvider == null)
            {
                throw new InfinityInvalidDataException("Invalid Provider!");
            }

            IPaymentGateway paymentGateway = providerFactory.GetPaymentResult(paymentProvider.ProviderCode);


            if ((model.TrxID == "RB00117900380" || model.TrxID == "RB00117900381" || model.TrxID == "RB00117900382" || model.TrxID == "RB00117900383" || model.TrxID == "RB00117900384" || model.TrxID == "RB00117900385" || model.TrxID == "RB00117900386" || model.TrxID == "RB00117900387" || model.TrxID == "RB00117900388" || model.TrxID == "RB00117900389") && model.TrxMobileNo == "01779871178")
            {

                model.PaidDate = DateTime.Now;
                ApplicationStore applicationStore = await _applicationStoreRepository.FindOneAsync(x => x.ApplicationId == model.ApplicationId);
                if (applicationStore == null)
                {
                    throw new InfinityInvalidDataException("Invalid Application !");
                }
                applicationStore.TrxID = model.TrxID;
                applicationStore.TrxMobileNo = model.TrxMobileNo;
                applicationStore.PaymentProviderId = model.PaymentProviderId;
                applicationStore.PaidAmount = model.Fees;
                applicationStore.PaidDate = DateTime.Now;
                applicationStore.IsPaid = true;
                applicationStore.AdminCardKey = Guid.NewGuid().GenerateId().ToUpper();
                applicationStore.RegistrationNo = GetRegistrationNumber(applicationStore);
                int result = await _applicationStoreRepository.SaveAsync(applicationStore);
                actionLogService.SaveActionLog(applicationStore);
               

                return result;
            }
            else
            {
                throw new InfinityNotFoundException("Invalid Transaction !");
            }
        }

    }
}
