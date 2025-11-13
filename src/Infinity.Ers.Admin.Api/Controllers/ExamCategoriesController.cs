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
    /// ExamCategory API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.ExamCategories)]
    [EnableCors("*", "*", "*")]
    public class ExamCategoriesController : BaseController
    {
        private readonly IExamCategoryService _examCategoryService;
        /// <summary>
        /// ExamCategoriesController constructor with IExamCategoryService
        /// </summary>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        public ExamCategoriesController(IExamCategoryService examCategoryService)
        {
            _examCategoryService = examCategoryService;
        }
        /// <summary>
        /// Get all ExamCategoryies
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{examCategory}],
        ///  total: total number of ExamCategoryies
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>List of ExamCategory</returns>
        [HttpGet]
        [Route("get-exam-categories")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetExamCategories(int ps, int pn,string qs)
        {
            int total = 0;
            List<ExamCategoryModel> models = _examCategoryService.GetExamCategories(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<ExamCategoryModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get ExamCategory by Id 
        /// </summary>
        /// <param name="examCategoryId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-exam-category")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamCategory(int examCategoryId)
        {
            ExamCategoryModel model = await _examCategoryService.GetExamCategory(examCategoryId);
            return Ok(new ResponseMessage<ExamCategoryModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save ExamCategory
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examCategory} 
        /// }
        /// </remarks>
        /// <param name="model">ExamCategory</param>
        /// <returns>
        /// a single ExamCategory object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-exam-category")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExamCategory([FromBody] ExamCategoryModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExamCategoryModel>()
            {
                Result = await _examCategoryService.SaveExamCategory(0, model)
            });
        }

        /// <summary>
        /// Update ExamCategory
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examCategory} 
        /// }
        /// </remarks>
        /// <param name="examCategoryId">examCategoryId</param>
        /// <param name="model">ExamCategory</param>
        /// <returns>A newly created ExamCategory</returns>
        /// <response code="201">Returns the updated ExamCategory</response>
        /// <response code="400">If the ExamCategory is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-exam-category/{examCategoryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExamCategory(int examCategoryId, [FromBody] ExamCategoryModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExamCategoryModel>()
            {
                Result = await _examCategoryService.SaveExamCategory(examCategoryId, model)
            });
        }
        /// <summary>
        /// Delete a ExamCategory
        /// </summary>
        /// <param name="examCategoryId">examCategoryId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-exam-category/{examCategoryId}")]
        public async Task<IHttpActionResult> DeleteExamCategory(int examCategoryId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result=await _examCategoryService.DeleteExamCategory(examCategoryId)
            });
        }
    }
}
