using Infinity.Ers.Admin.Api.Models;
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
    /// <summary>
    /// Examination API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Examinations)]
    [EnableCors("*", "*", "*")]
    public class ExaminationController : BaseController
    {
        private readonly IExaminationService _examinationService;
        private readonly IExamCategoryService _examCategoryService;
        /// <summary>
        /// ExaminationController constructor with IExaminationService
        /// </summary>
        /// <param name="examinationService">Instance of IExaminationService</param>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        public ExaminationController(IExaminationService examinationService, IExamCategoryService examCategoryService)
        {
            _examinationService = examinationService;
            _examCategoryService = examCategoryService;
        }

        /// <summary>
        /// Get all Examinations
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{examination}],
        ///  total: total number of examinations
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-examinations")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetExaminations(int ps, int pn, string qs)
        {
            int total = 0;
            List<ExaminationModel> models = _examinationService.GetExaminations(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ExaminationModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Examination by Id 
        /// </summary>
        /// <param name="examinationId"></param>
        /// <returns>a single Examination object</returns>

        [HttpGet]
        [Route("get-examination")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamination(int examinationId)
        {
            ExaminationModel model = await _examinationService.GetExamination(examinationId);
            List<SelectModel> models = _examCategoryService.GetExamCategories();
            return Ok(new ResponseMessage<ExaminationViewModel>()
            {
                Result = new ExaminationViewModel()
                {
                    ExamCategories = models,
                    Examination = model
                }
            });
        }
        /// <summary>
        /// Save Examination
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examination} 
        /// }
        /// </remarks>
        /// <param name="model">Examination</param>
        /// <returns>
        /// a single Examination object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-examination")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExamination([FromBody] ExaminationModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExaminationModel>()
            {
                Result = await _examinationService.SaveExamination(0, model)
            });
        }

        /// <summary>
        /// Update Examination
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examination} 
        /// }
        /// </remarks>
        /// <param name="examinationId">examinationId</param>
        /// <param name="model">Examination</param>
        /// <returns>A newly created Examination</returns>
        /// <response code="201">Returns the updated Examination</response>
        /// <response code="400">If the Examination is null</response> 
        [HttpPut]
        [Route("update-examination/{examinationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExamination(int examinationId, [FromBody] ExaminationModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExaminationModel>()
            {
                Result = await _examinationService.SaveExamination(examinationId, model)
            });
        }

        /// <summary>
        /// Delete a Examination
        /// </summary>
        /// <param name="examinationId">examinationId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-examination/{examinationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteExamination(int examinationId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _examinationService.DeleteExamination(examinationId)
            });
        }
    }
}
