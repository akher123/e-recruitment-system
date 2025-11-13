using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Subject API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Subjects)]
    [EnableCors("*", "*", "*")]
    public class SubjectsController : BaseController
    {
        private readonly ISubjectService _subjectService;
        private readonly IExaminationService _examinationService;
        private readonly IExamCategoryService _examCategoryService;
        /// <summary>
        /// SubjectsController constructor with ISubjectService
        /// </summary>
        /// <param name="subjectService">Instance of ISubjectService</param>
        /// <param name="examinationService">Instance of IExaminationService</param>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        public SubjectsController(ISubjectService subjectService, IExaminationService examinationService, IExamCategoryService examCategoryService)
        {
            this._subjectService = subjectService;
            this._examinationService = examinationService;
            this._examCategoryService = examCategoryService;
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
        [Route("get-subjects")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetSubjects(int ps, int pn, string qs)
        {
            int total = 0;
            List<SubjectModel> subjects = _subjectService.GetSubjects(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<SubjectModel>>()
            {
                Result = subjects,
                Total = total
            });
        }

        /// <summary>
        /// Get Subject by Id 
        /// </summary>
        /// <param name="subjectId">subjectId</param>
        /// <returns>Return a single instance of Subject</returns>
        [HttpGet]
        [Route("get-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetSubject(int subjectId)
        {
            SubjectViewModel model = new SubjectViewModel();
            model.Subject= await _subjectService.GetSubject(subjectId);
            return Ok(new ResponseMessage<SubjectViewModel>
            {
                Result =model
            });
        }

        /// <summary>
        /// Save Subject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {subject} 
        /// }
        /// </remarks>
        /// <param name="model">Subject</param>
        /// <returns>
        /// a single of Subject object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveSubject([FromBody] SubjectModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<SubjectModel>
            {
                Result = await _subjectService.SaveSubject(0, model)
            });
        }

        /// <summary>
        /// Update Subject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {subject} 
        /// }
        /// </remarks>
        /// <param name="subjectId">subjectId</param>
        /// <param name="model">Subject</param>
        /// <returns>A newly created Subject</returns>
        /// <response code="201">Returns the updated Subject</response>
        /// <response code="400">If the Subject is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-subject/{subjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateSubject(int subjectId, [FromBody] SubjectModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<SubjectModel>
            {
                Result = await _subjectService.SaveSubject(subjectId, model)
            });
        }

        /// <summary>
        /// Delete a Subject
        /// </summary>
        /// <param name="subjectId">subjectId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-subject/{subjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteSubject(int subjectId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _subjectService.DeleteSubject(subjectId)
            });
        }
        [HttpGet]
        [Route("get-examination-select-models/{examcategoryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExaminationSelectModelByExamCategory(int examcategoryId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await _examinationService.GetExaminationSelectModelByExamCategory(examcategoryId)
            });
        }
    }
}
