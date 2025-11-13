using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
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
    /// Trainings API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Trainings)]
    [EnableCors("*", "*", "*")]
    public class TrainingsController : BaseController
    {
        private readonly ITrainingService trainnigService;
        private readonly IEducationalQualificationService educationalQualificationService;
        /// <summary>
        /// TrainingsController constructor with ITrainingService
        /// </summary>
        /// <param name="trainnigService">Instance of ITrainingService</param>
        /// <param name="educationalQualificationService">Instance of IEducationalQualificationService</param>
        public TrainingsController(ITrainingService trainnigService, 
            IEducationalQualificationService educationalQualificationService)
        {
            this.trainnigService = trainnigService;
            this.educationalQualificationService = educationalQualificationService;
        }

        /// <summary>
        /// Get all Training
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{training}],
        ///  total: total number of Training
        /// }
        /// </remarks>
        /// <returns>Return list of Employment object</returns>
        [HttpGet]
        [Route("get-trainings")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetTrainings()
        {
            List<TrainingModel> models = trainnigService.GetTrainings();
            return Ok(new ResponseMessage<List<TrainingModel>>()
            {
                Result = models
            });

        }

        /// <summary>
        /// Get Training by Id 
        /// </summary>
        /// <param name="trainingId">trainingId</param>
        /// <returns>Return a single instance of Training</returns>
        [HttpGet]
        [Route("get-training")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetTraining(int trainingId)
        {
            TrainingViewModel model = new TrainingViewModel();
            model.Training = await trainnigService.GetTraining(trainingId);
            model.Years = educationalQualificationService.GetYearSelectModel();
            model.DurationTypes = trainnigService.GetDurationTypeSelectModel();
            return Ok(new ResponseMessage<TrainingViewModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Training
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {trainingModel} 
        /// }
        /// </remarks>
        /// <param name="model">TrainingModel</param>
        /// <returns>
        /// a single TrainingModel object
        /// </returns>
        [HttpPost]
        [Route("save-training")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveTraining([FromBody] TrainingModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<TrainingModel>()
            {
                Result = await trainnigService.SaveTraining(0, model)
            });
        }

        /// <summary>
        /// Update Training
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {trainingModel} 
        /// }
        /// </remarks>
        /// <param name="trainingId">trainingId</param>
        /// <param name="model">TrainingModel</param>
        /// <returns>A newly created TrainingModel</returns>
        /// <response code="201">Returns the updated TrainingModel</response>
        /// <response code="400">If the TrainingModel is null</response> 
        [HttpPut]
        [Route("update-training/{trainingId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> UpdateTraining(int trainingId, [FromBody] TrainingModel model)
        {
            model.ModifiedBy = base.UserId;
            model.ModifiedDate = DateTime.Now;
            return Ok(new ResponseMessage<TrainingModel>()
            {
                Result = await trainnigService.SaveTraining(trainingId, model)
            });
        }

        /// <summary>
        /// Delete a Training
        /// </summary>
        /// <param name="trainingId">trainingId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-training/{trainingId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> DeleteTraining(int trainingId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await trainnigService.DeleteTraining(trainingId)
            });
        }

    }
}
