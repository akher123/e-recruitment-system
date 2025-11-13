using Infinity.Ers.Admin.Api.Models;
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

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Result API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Results)]
    [EnableCors("*", "*", "*")]
    public class ResultsController : BaseController
    {
        private readonly IResultService _resultService;
        private readonly IExamCategoryService _examCategoryService;
        /// <summary>
        /// ResultsController constructor with IResultService
        /// </summary>
        /// <param name="resultService">Instance of IResultService</param>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        public ResultsController(IResultService resultService, IExamCategoryService examCategoryService)
        {
            _resultService = resultService;
            _examCategoryService = examCategoryService;
        }

        /// <summary>
        /// Get all Result
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{result}],
        ///  total: total number of Result
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Result object</returns>
        [HttpGet]
        [Route("get-results")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetResults(int ps, int pn, string qs)
        {
            int total = 0;
            List<ResultModel> models = _resultService.GetResults(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ResultModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Result by Id 
        /// </summary>
        /// <param name="resultId">resultId</param>
        /// <returns>Return a single instance of Result</returns>
        [HttpGet]
        [Route("get-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetResult(int resultId)
        {
            ResultModel model = await _resultService.GetResult(resultId);
            List<SelectModel> examCategories = _examCategoryService.GetExamCategories();
            return Ok(new ResponseMessage<ResultViewModel>
            {
                Result = new ResultViewModel
                {
                    ExamCategories = examCategories,
                    Result = model
                }
            });
        }

        /// <summary>
        /// Save Result
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {result} 
        /// }
        /// </remarks>
        /// <param name="model">Result</param>
        /// <returns>
        /// a single of Result object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveResult([FromBody]ResultModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ResultModel>()
            {
                Result = await _resultService.SaveResult(0, model)
            });
        }

        /// <summary>
        /// Update Result
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {result} 
        /// }
        /// </remarks>
        /// <param name="resultId">resultId</param>
        /// <param name="model">Result</param>
        /// <returns>A newly created Result</returns>
        /// <response code="201">Returns the updated Result</response>
        /// <response code="400">If the Result is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-result/{resultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateDistrict(int resultId, [FromBody]ResultModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ResultModel>()
            {
                Result = await _resultService.SaveResult(resultId, model)
            });
        }

        /// <summary>
        /// Delete a Result
        /// </summary>
        /// <param name="resultId">resultId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-result/{resultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteResult(int resultId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _resultService.DeleteResult(resultId)
            });
        }
    }
}
