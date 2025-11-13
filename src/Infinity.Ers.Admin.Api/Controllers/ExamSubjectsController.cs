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
  /// ExamSubject API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.ExamSubjects)]
    public class ExamSubjectsController:BaseController
    {
        private readonly IExamSubjectService examSubjectService;
        private readonly IExamCategoryService examCategoryService;
        private readonly IExaminationService examinationService;
        /// <summary>
        /// ExamSubjectsController constructor with IExamSubjectService
        /// </summary>
        /// <param name="examSubjectService">Instance of IExamSubjectService</param>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        /// <param name="examinationService">Instance of IExaminationService</param>
        public ExamSubjectsController(IExamSubjectService examSubjectService, IExamCategoryService examCategoryService, IExaminationService examinationService)
        {
            this.examSubjectService = examSubjectService;
            this.examCategoryService = examCategoryService;
            this.examinationService = examinationService;
        }
        /// <summary>
        /// Get all Subject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{subject}],
        ///  total: total number of Subject
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Subject object</returns>
        [HttpGet]
        [Route("get-exam-subjects")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetSubjects(int ps, int pn, string qs)
        {
            int total = 0;
            List<ExamSubjectModel> examSubjectModel = examSubjectService.GetExamSubjects(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ExamSubjectModel>>()
            {
                Result = examSubjectModel,
                Total = total
            });
        }

        /// <summary>
        /// Get ExamSubject by Id 
        /// </summary>
        /// <param name="examSubjectId">examSubjectId</param>
        /// <returns>Return a single instance of ExamSubject</returns>
        [HttpGet]
        [Route("get-exam-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamSubject(int examSubjectId)
        {
            ExamSubjectViewModel model = new ExamSubjectViewModel();
            model.ExamCategories = await examCategoryService.GetExamCategorySelectModels();
            model.ExamSubject = await examSubjectService.GetExamSubject(examSubjectId);
            if(examSubjectId>0&& model.ExamSubject != null)
            {
                model.Examinations = await examinationService.GetExaminationSelectModelByExamCategory(model.ExamSubject.Examination.ExamCategoryId);
            }
            else
            {
                model.Examinations = new List<SelectModel>();
            }
            return Ok(new ResponseMessage<ExamSubjectViewModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save ExamSubject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examSubject} 
        /// }
        /// </remarks>
        /// <param name="model">ExamSubject</param>
        /// <returns>
        /// a single ExamSubject object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-exam-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExamSubject([FromBody] ExamSubjectModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExamSubjectModel>()
            {
                Result = await examSubjectService.SaveExamSubject(0, model)
            });
        }
        /// <summary>
        /// Update examSubject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examSubject} 
        /// }
        /// </remarks>
        /// <param name="examSubjectId">examSubjectId</param>
        /// <param name="model">ExamSubject</param>
        /// <returns>A newly created ExamSubject</returns>
        /// <response code="201">Returns the updated ExamSubject</response>
        /// <response code="400">If the ExamSubject is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-exam-subject/{examSubjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExamSubject(int examSubjectId, [FromBody] ExamSubjectModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExamSubjectModel>()
            {
                Result = await examSubjectService.SaveExamSubject(examSubjectId, model)
            });
        }
        /// <summary>
        /// Delete a ExamSubject
        /// </summary>
        /// <param name="examSubjectId">examSubjectId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-exam-subject/{examSubjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteExamSubject(int examSubjectId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await examSubjectService.DeleteExamSubject(examSubjectId)
            });
        }

        /// <summary>
        /// Get examination list to populate on dropdown by examcategoryId
        /// </summary>
        /// <param name="examcategoryId">examcategoryId</param>
        /// <returns>Return list of examination</returns>
        [HttpGet]
        [Route("get-examination-select-models/{examcategoryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExaminationSelectModelByExamCategory(int examcategoryId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await examinationService.GetExaminationSelectModelByExamCategory(examcategoryId)
            });
        }
    }
}
