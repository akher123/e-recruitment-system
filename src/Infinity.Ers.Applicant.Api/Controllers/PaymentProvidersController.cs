using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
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
    /// PaymentProviders API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.PaymentProviders)]
    [EnableCors("*","*","*")]
    public class PaymentProvidersController:BaseController
    {
        private readonly IPaymentProviderService _paymentProviderService;
        /// <summary>
        /// PaymentProvidersController constructor with IPaymentProviderService
        /// </summary>
        /// <param name="paymentProviderService">Instance of IPaymentProviderService</param>
        public PaymentProvidersController(IPaymentProviderService paymentProviderService)
        {
            _paymentProviderService = paymentProviderService;
        }


        /// <summary>
        /// Get all PaymentProvider
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{paymentProvider}],
        ///  total: total number of PaymentProvider
        /// }
        /// </remarks>
        /// <returns>Return list of PaymentProvider object</returns>
        [HttpGet]
        [Route("get-payment-providers")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetPaymentProviders()
        {
            int total = 0;
            List<PaymentProviderModel> models = _paymentProviderService.GetPaymentProviders();
            return Ok(new ResponseMessage<List<PaymentProviderModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get PaymentProvider by Id 
        /// </summary>
        /// <param name="paymentProviderId">paymentProviderId</param>
        /// <returns>Return a single instance of PaymentProvider</returns>
        [HttpGet]
        [Route("get-payment-provider")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetPaymentProvider(int paymentProviderId)
        {
            PaymentProviderModel model = await _paymentProviderService.GetPaymentProvider(paymentProviderId);
            return Ok(new ResponseMessage<PaymentProviderModel>()
            {
                Result = model
            });
        }
    }
}
