using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{ /// <summary>
  /// ApplicantResultsController API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.ApplicantResults)]
    [EnableCors("*", "*", "*")]
    public class ApplicantResultsController : BaseController
    {
        private readonly IApplicantResultService applicantResultService;
        private readonly ICircularService circularService;
        private readonly ICircularDetailService circularDetailService;
        private readonly IExamTypeService examTypeService;
        /// <summary>
        /// ApplicantResultsController constructor with IApplicantResultService
        /// </summary>
        /// <param name="examTypeService">Instance of IExamTypeService</param>
        /// <param name="circularDetailService">Instance of ICircularDetailService</param>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name="applicantResultService">Instance of IApplicantResultService</param>
        public ApplicantResultsController(IExamTypeService examTypeService, ICircularDetailService circularDetailService, ICircularService circularService, IApplicantResultService applicantResultService)
        {
            this.circularDetailService = circularDetailService;
            this.circularService = circularService;
            this.applicantResultService = applicantResultService;
            this.examTypeService = examTypeService;
        }

        /// <summary>
        /// Get all ApplicantResult
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{applicantResult}],
        ///  total: total number of ApplicantResult
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of ApplicantResult object</returns>
        [HttpGet]
        [Route("get-applicant-results")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetApplicantResults(int ps, int pn, string qs)
        {
            int total = 0;
            List<ApplicantResultModel> models = applicantResultService.GetApplicantResults(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ApplicantResultModel>>()
            {
                Result = models,
                Total = total
            });

        }
        /// <summary>
        /// Get ApplicantResult by Id 
        /// </summary>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <returns>Return a single instance of ApplicantResult</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-applicant-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetApplicantResult(int applicantResultId)
        {
            ApplicantResultViewModel vm = new ApplicantResultViewModel();
            vm.ExamTypes = await examTypeService.GetExamTypeSelectModels();
            vm.ApplicantResult = await applicantResultService.GetApplicantResult(applicantResultId);
            vm.Circulars = await circularService.GetCircularSelectModels();
            if (vm.ApplicantResult.ApplicantResultId > 0)
            {
                vm.CircularDetails = await circularDetailService.GetCircularDetailSelectModelByCircular(vm.ApplicantResult.CircularId);
            }

            return Ok(new ResponseMessage<ApplicantResultViewModel>()
            {
                Result = vm

            });
        }

        /// <summary>
        /// Save ApplicantResult
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {applicantResult} 
        /// }
        /// </remarks>
        /// <param name="model">ApplicantResult</param>
        /// <returns>
        /// a single ApplicantResult object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-applicant-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveApplicantResult([FromBody]ApplicantResultModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ApplicantResultModel>()
            {
                Result = await applicantResultService.SaveApplicantResult(0, model)
            });
        }

        /// <summary>
        /// Update ApplicantResult
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {applicantResult} 
        /// }
        /// </remarks>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <param name="model">ApplicantResultModel</param>
        /// <returns>A newly created ApplicantResult</returns>
        /// <response code="201">Returns the updated ApplicantResult</response>
        /// <response code="400">If the ApplicantResult is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-applicant-result/{applicantResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateApplicantResult(int applicantResultId, [FromBody]ApplicantResultModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ApplicantResultModel>()
            {
                Result = await applicantResultService.SaveApplicantResult(applicantResultId, model)
            });
        }


        /// <summary>
        /// Get Circular Detail dropdown data  by Circular Id 
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return list of circular details for populating data on dropdown</returns>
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
        /// Initail process to store applicants result by applicantResultId
        /// </summary>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <returns>Returns the process is succeeded or failed </returns>
        [HttpPut]
        [ModelValidation]
        [Route("process-one-applicant-result/{applicantResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> ProcessOneApplicantResult(int applicantResultId, [FromBody]ApplicantResultModel model)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await applicantResultService.ProcessOneApplicantResult(applicantResultId)
            });
        }
        /// <summary>
        /// Get Temporary result data  by applicantResultId 
        /// </summary>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <returns>Return list of results</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-temp-applicant-results")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetTempApplicantResults(int applicantResultId)
        {
            List<TempResultModel> tempResultModels = applicantResultService.GetTempApplicantResult(applicantResultId);
            return Ok(new ResponseMessage<List<TempResultModel>>()
            {
                Result = tempResultModels
            });
        }
        /// <summary>
        /// Final process to store applicants result by applicantResultId
        /// </summary>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <returns>Returns the process is succeeded or failed </returns>
        [HttpPut]
        [ModelValidation]
        [Route("process-final-applicant-result/{applicantResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult ProcessFinalApplicantResult(int applicantResultId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = applicantResultService.ProcessFinalApplicantResult(applicantResultId)
            });
        }
        /// <summary>
        /// Delete a ApplicantResult by applicantResultId
        /// </summary>
        /// <param name="applicantResultId">applicantResultId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-applicant-result/{applicantResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteApplicantResult(int applicantResultId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await applicantResultService.DeleteApplicantResult(applicantResultId)
            });
        }

    }
}
