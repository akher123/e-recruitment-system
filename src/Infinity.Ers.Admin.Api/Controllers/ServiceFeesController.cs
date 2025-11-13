using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    [RoutePrefix(AdminRoutePrefix.ServiceFees)]
    [EnableCors("*", "*", "*")]
    public class ServiceFeesController:BaseController
    {
        private readonly  IServiceFeeService serviceFeeService;
        public ServiceFeesController(IServiceFeeService serviceFeeService)
        {
            this.serviceFeeService = serviceFeeService;
        }

        [HttpGet]
        [Route("get-service-fees")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetServiceFees(int ps, int pn, string qs)
        {
            int total = 0;
            List<ServiceFeeModel> models = serviceFeeService.GetServiceFees(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ServiceFeeModel>>()
            {
                Result = models,
                Total = total
            });
        }
        [HttpGet]
        [Route("get-service-fee")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetServiceFee(int serviceFeeId)
        {
            ServiceFeeModel model = await serviceFeeService.GetServiceFee(serviceFeeId);
            return Ok(new ResponseMessage<ServiceFeeModel>()
            {
                Result = model
            });
        }

        [HttpPost]
        [ModelValidation]
        [Route("save-service-fee")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveServiceFee([FromBody] ServiceFeeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ServiceFeeModel>()
            {
                Result = await serviceFeeService.SaveServiceFee(0, model)
            });
        }

        [HttpPut]
        [ModelValidation]
        [Route("update-service-fee/{serviceFeeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateGrade(int serviceFeeId, [FromBody] ServiceFeeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ServiceFeeModel>()
            {
                Result = await serviceFeeService.SaveServiceFee(serviceFeeId, model)
            });
        }

        [HttpDelete]
        [Route("delete-service-fee/{serviceFeeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteServiceFee(int serviceFeeId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await serviceFeeService.DeleteServiceFee(serviceFeeId)
            });
        }

        [Route("get-service-fee-period/{period}")]
        [AllowAnonymous]
        public async Task<IHttpActionResult>GetServiceFeeByPeriod(int period)
        {
            return Ok(new ResponseMessage<double>()
            {
                Result = await serviceFeeService.GetServiceFeeByPeriod(period)
            });
        }
        [Route("save-registration-fee")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> SaveRegFee(RegistrationFeeModel model)
        {
            return Ok(new ResponseMessage<bool>()
            {
               //   Result = await serviceFeeService.SaveRegFee(model)
                Result = true
            }); 
        }
    }
}
