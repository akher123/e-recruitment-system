using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// Payments API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Payments)]
    [EnableCors("*", "*", "*")]
    public class PaymentsController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentProviderService _paymentProviderService;
        /// <summary>
        /// PaymentsController constructor with IPaymentService,IPaymentProviderService
        /// </summary>
        /// <param name="paymentService">Instance of IPaymentService</param>
        /// <param name="paymentProviderService">Instance of IPaymentProviderService</param>
        public PaymentsController(IPaymentService paymentService, IPaymentProviderService paymentProviderService)
        {
            _paymentService = paymentService;
            _paymentProviderService = paymentProviderService;
        }


        /// <summary>
        /// Get all non-cadre unpaid applications
        /// </summary>
        /// <returns>Return non-cadre unpaid applications</returns>
        [HttpGet]
        [Route("get-non-cadre-unpaid-applications")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreUnpaidApplications()
        {
            PaymentViewModel model = new PaymentViewModel();
            model.NonCadreUnpaidApplications = _paymentService.GetNonCadreUnpaidApplications();
            return Ok(new ResponseMessage<PaymentViewModel>()
            {
                Result = model
            });

        }

        /// <summary>
        /// Get all cadre unpaid applications
        /// </summary>
        /// <returns>Return cadre unpaid applications</returns>
        [HttpGet]
        [Route("get-cadre-unpaid-applications")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreUnpaidApplications()
        {
            PaymentViewModel model = new PaymentViewModel();
            model.CadreUnpaidApplications = _paymentService.GetCadreUnpaidApplications();
            return Ok(new ResponseMessage<PaymentViewModel>()
            {
                Result = model
            });

        }

        /// <summary>
        /// Non-cadre payment for an application
        /// </summary>
        /// <returns>
        /// Return non-cadre payment data
        /// </returns>
        [HttpGet]
        [Route("non-cadre-payment-for-applicationId")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadrePaymentUI(long applicationId)
        {
            PaymentViewModel model = new PaymentViewModel();
            model.PaymentProviderSelectModels = _paymentProviderService.GetPaymentProviderSelectModels();
            model.UnpaidNonCadreApplicaitonByApplicationId = _paymentProviderService.GetNonCadreUnpaidApplicaitonByApplicationId(applicationId);

            return Ok(new ResponseMessage<PaymentViewModel>()
            {
                Result = model
            });
        }


        /// <summary>
        ///  Payment for non-cadre post 
        /// </summary>
        [HttpPost]
        [Route("payment-for-non-cadre-post")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> PaymentForNonCadrePost(ApplicationStoreModel model)
        {
            int result = await _paymentService.NonCadrePayment(model);

            return Ok(new ResponseMessage<int>()
            {
                Result = result
            });
        }

        /// <summary>
        /// Cadre payment for an application
        /// </summary>
        /// <returns>
        /// Return cadre payment data
        /// </returns>
        [HttpGet]
        [Route("cadre-payment-for-applicationId")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadrePaymentUI(long applicationId)
        {
            PaymentViewModel model = new PaymentViewModel();
            model.PaymentProviderSelectModels = _paymentProviderService.GetPaymentProviderSelectModels();
            model.UnpaidCadreApplicaitonByApplicationId = _paymentProviderService.UnpaidCadreApplicaitonByApplicationId(applicationId);

            return Ok(new ResponseMessage<PaymentViewModel>()
            {
                Result = model
            });
        }


        /// <summary>
        ///  Payment for cadre post 
        /// </summary>
        [HttpPost]
        [Route("payment-for-cadre-post")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> PaymentForCadrePost(ApplicationStoreModel model)
        {
            int result = await _paymentService.CadrePayment(model);

            return Ok(new ResponseMessage<ApplicationStoreModel>()
            {
                Result = model
            });
        }
    }
}
