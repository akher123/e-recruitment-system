using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{ /// <summary>
  /// BasicSeatPlans API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.BasicSeatPlans)]
    [EnableCors("*", "*", "*")]
    public class BasicSeatPlansController : BaseController
    {
        private readonly IBasicSeatPlanService basicSeatPlanService;
        private readonly ICircularService circularService;
        private readonly ICircularDetailService circularDetailService;
        private readonly IExamTypeService examTypeService;
        /// <summary>
        /// BasicSeatPlansController constructor with IBasicSeatPlanService
        /// </summary>
        /// <param name="examTypeService">Instance of IExamTypeService</param>
        /// <param name="basicSeatPlanService">Instance of IBasicSeatPlanService</param>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name="circularDetailService">Instance of ICircularDetailService</param>
        public BasicSeatPlansController(IExamTypeService examTypeService, IBasicSeatPlanService basicSeatPlanService, ICircularService circularService, ICircularDetailService circularDetailService)
        {
            this.basicSeatPlanService = basicSeatPlanService;
            this.circularService = circularService;
            this.circularDetailService = circularDetailService;
            this.examTypeService = examTypeService;
        }

        /// <summary>
        /// Get all BasicSeatPlan
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{basicSeatPlan}],
        ///  total: total number of BasicSeatPlan
        /// }
        /// </remarks>
        /// <returns>Return list of BasicSeatPlan object</returns>
        [HttpGet]
        [Route("get-basic-seat-plans")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetBasicSeatPlans()
        {
            List<BasicSeatPlanModel> models = await basicSeatPlanService.GetBasicSeatPlans();
            return Ok(new ResponseMessage<List<BasicSeatPlanModel>>()
            {
                Result = models
            });
        }
        /// <summary>
        ///Get BasicSeatPlan by Id 
        /// </summary>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <returns>Return a single instance of BasicSeatPlan</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-basic-seat-plan")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetBasicSeatPlan(int basicSeatPlanId)
        {
            BasicSeatPlanViewModel vm = new BasicSeatPlanViewModel();
            vm.BasicSeatPlan = await basicSeatPlanService.GetBasicSeatPlan(basicSeatPlanId);
            vm.Circulars = await circularService.GetCircularSelectModels();
            if (vm.BasicSeatPlan.BasicSeatPlanId > 0)
            {
                vm.CircularDetails = await circularDetailService.GetCircularDetailSelectModelByCircular(vm.BasicSeatPlan.CircularId);
            }
            vm.ExamTypes = await examTypeService.GetExamTypeSelectModels();
            return Ok(new ResponseMessage<BasicSeatPlanViewModel>()
            {
                Result = vm

            });
        }
        /// <summary>
        /// Save BasicSeatPlan
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {basicSeatPlan} 
        /// }
        /// </remarks>
        /// <param name="model">BasicSeatPlan</param>
        /// <returns>
        /// a single BasicSeatPlan object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-basic-seat-plan")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveBasicSeatPlan([FromBody]BasicSeatPlanModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<BasicSeatPlanModel>()
            {
                Result = await basicSeatPlanService.SaveBasicSeatPlan(0, model)
            });
        }
        /// <summary>
        /// Update basicSeatPlanId
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {basicSeatPlan} 
        /// }
        /// </remarks>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <param name="model">BasicSeatPlan</param>
        /// <returns>A newly created BasicSeatPlan</returns>
        /// <response code="201">Returns the updated BasicSeatPlan</response>
        /// <response code="400">If the BasicSeatPlan is null</response> 

        [HttpPut]
        [ModelValidation]
        [Route("update-basic-seat-plan/{basicSeatPlanId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateBasicSeatPlan(int basicSeatPlanId, [FromBody]BasicSeatPlanModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<BasicSeatPlanModel>()
            {
                Result = await basicSeatPlanService.SaveBasicSeatPlan(basicSeatPlanId, model)
            });
        }
        /// <summary>
        /// Delete a BasicSeatPlan
        /// </summary>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-basic-seat-plan/{basicSeatPlanId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteBasicSeatPlan(int basicSeatPlanId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await basicSeatPlanService.DeleteBasicSeatPlan(basicSeatPlanId)
            });
        }

        /// <summary>
        /// Get CircularDetail by circular 
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return list of Circular Detail objects</returns>
        [HttpGet]
        [Route("get-circular-detail-select-models/{circularId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircularDetailSelectModelByCircular(int circularId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await circularDetailService.GetCircularDetailSelectModelByCircular(circularId)
            });
        }

        /// <summary>
        /// Download Sealplan
        /// </summary>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <returns>Seatplan information is exported as pdf or xls format</returns>
        [HttpGet]
        [Route("download-seat-plan")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage DownloadSeatPlan(int basicSeatPlanId)
        {
            var seatPlan = basicSeatPlanService.DownloadSeatPlan(basicSeatPlanId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(seatPlan) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "SeatPlan.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }

    }
}
