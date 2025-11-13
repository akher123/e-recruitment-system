using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// EducationalQualifications API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.EducationalQualifications)]
    [EnableCors("*", "*", "*")]
    public class EducationalQualificationsController : BaseController
    {
        private readonly IEducationalQualificationService _educationalQualificationService;
        private readonly IExamCategoryService _examCategoryService;
        private readonly IExaminationService _examinationService;
        private readonly IBoardService _boardService;
        private readonly ISubjectService _subjectService;
        private readonly IResultService _resultService;

        /// <summary>
        /// EducationalQualificationsController constructor with IEducationalQualificationService
        /// </summary>
        /// <param name="educationalQualificationService">Instance of IEducationalQualificationService</param>
        /// <param name="examCategoryService">Instance of IExamCategoryService</param>
        /// <param name="examinationService">Instance of IExaminationService</param>
        /// <param name="boardService">Instance of IBoardService</param>
        /// <param name="subjectService">Instance of ISubjectService</param>
        /// <param name="resultService">Instance of IResultService</param>
        public EducationalQualificationsController(IEducationalQualificationService educationalQualificationService,
            IExamCategoryService examCategoryService,
            IExaminationService examinationService,
            IBoardService boardService,
            ISubjectService subjectService,
            IResultService resultService)
        {
            _educationalQualificationService = educationalQualificationService;
            _examCategoryService = examCategoryService;
            _examinationService = examinationService;
            _boardService = boardService;
            _subjectService = subjectService;
            _resultService = resultService;
        }

        /// <summary>
        /// Get all EducationalQualification
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{educationalQualification}],
        ///  total: total number of EducationalQualification
        /// }
        /// </remarks>
        /// <returns>Return list of EducationalQualification object</returns>
        [HttpGet]
        [Route("get-educational-qualifications")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetEducationalQualifications()
        {
            List<EducationQualificationModel> models = _educationalQualificationService.GetEducationalQualifications();
            return Ok(new ResponseMessage<List<EducationQualificationModel>>()
            {
                Result = models
            });

        }
        /// <summary>
        /// Get EducationalQualification by Id 
        /// </summary>
        /// <param name="educationQualificationId">educationQualificationId</param>
        /// <returns>Return a single instance of EducationalQualification</returns>
        [HttpGet]
        [Route("get-educational-qualification")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetEducationalQualification(int educationQualificationId)
        {
            EducationalQualificationViewModel model = new EducationalQualificationViewModel();
            model.EducationQualification = await _educationalQualificationService.GetEducationalQualification(educationQualificationId);
            model.ExamCategories = await _examCategoryService.GetExamCategorySelectModels();

            model.Years = _educationalQualificationService.GetYearSelectModel();
            model.CourseDurations = _educationalQualificationService.GetDurationSelectModel();

            if (model.EducationQualification != null && educationQualificationId > 0)
            {
                model.Examinations = await _examinationService.GetExaminationSelectModelByExamCategory(model.EducationQualification.ExamCategoryId);
                model.Results = await _resultService.ResultsSelectModel(model.EducationQualification.ExamCategoryId);
                model.Boards = await _boardService.BoardsSelectModel(model.EducationQualification.ExamCategoryId);
                model.Subjects = await _subjectService.GetSubjectsSelectModelByExamination(model.EducationQualification.ExaminationId);
                model.Years = _educationalQualificationService.GetYearSelectModel();
                model.CourseDurations = _educationalQualificationService.GetDurationSelectModel();
            }

            return Ok(new ResponseMessage<EducationalQualificationViewModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save EducationalQualification
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {educationalQualification} 
        /// }
        /// </remarks>
        /// <param name="model">EducationalQualification</param>
        /// <returns>
        /// a single EducationalQualification object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-educational-qualification")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveEducationalQualification([FromBody] EducationQualificationModel model)
        {
            model.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            return Ok(new ResponseMessage<EducationQualificationModel>()
            {
                Result = await _educationalQualificationService.SaveEducationQualification(0, model)
            });
        }

        /// <summary>
        /// Update EducationalQualification
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {educationalQualification} 
        /// }
        /// </remarks>
        /// <param name="educationQualificationId">educationQualificationId</param>
        /// <param name="model">EducationalQualification</param>
        /// <returns>A newly created EducationalQualification</returns>
        /// <response code="201">Returns the updated EducationalQualification</response>
        /// <response code="400">If the EducationalQualification is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-educational-qualification/{educationQualificationId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> UpdateEducationalQualification(int educationQualificationId, [FromBody] EducationQualificationModel model)
        {
            model.ModifiedBy = ConfigurationResolver.Get().LoggedInUser.UserId;
            return Ok(new ResponseMessage<EducationQualificationModel>()
            {
                Result = await _educationalQualificationService.SaveEducationQualification(educationQualificationId, model)
            });
        }

        /// <summary>
        /// Delete a EducationalQualification
        /// </summary>
        /// <param name="educationQualificationId">educationQualificationId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-educational-qualification/{educationQualificationId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> DeleteEducationalQualification(int educationQualificationId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _educationalQualificationService.DeleteEducationalQualification(educationQualificationId)
            });
        }

        /// <summary>
        /// Get examinations to populate into dropdown
        /// </summary>
        /// <param name="examcategoryId">examcategoryId</param>
        /// <returns>
        /// Returns list of examination by examcategoryId
        /// </returns>
        [HttpGet]
        [Route("get-examination-select-models/{examcategoryId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetExaminationSelectModelByExamCategory(int examcategoryId = 0)
        {
            EducationalQualificationViewModel model = new EducationalQualificationViewModel();
            model.ExamCategory = await _examCategoryService.GetExamCategory(examcategoryId);
            model.Examinations = await _examinationService.GetExaminationSelectModelByExamCategory(examcategoryId);
            model.Boards = await _boardService.BoardsSelectModel(examcategoryId);
            model.Results = await _resultService.ResultsSelectModel(examcategoryId);
            return Ok(new ResponseMessage<EducationalQualificationViewModel>
            {
                Result = model
            });
        }
        /// <summary>
        /// Get subjects to populate into dropdown
        /// </summary>
        /// <param name="examinationId">examinationId</param>
        /// <returns>
        /// Returns list of subject by examinationId
        /// </returns>
        [HttpGet]
        [Route("get-subject-select-models/{examinationId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetSubjectsSelectModelByExamination(int examinationId)
        {
            List<SelectModel> subjects = await _subjectService.GetSubjectsSelectModelByExamination(examinationId);
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = subjects
            });
        }
    }
}
