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
    /// Employments API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Employments)]
    [EnableCors("*", "*", "*")]
    public class EmploymentsController : BaseController
    {
        private readonly IEmploymentService employmentService;
        private readonly IEmploymentTypeService employmentTypeService;
        /// <summary>
        /// EmploymentsController constructor with IEmploymentService
        /// </summary>
        /// <param name="employmentService">Instance of IEmploymentService</param>
        /// <param name="employmentTypeService">Instance of IEmploymentTypeService</param>
        public EmploymentsController(IEmploymentService employmentService, 
            IEmploymentTypeService employmentTypeService)
        {
            this.employmentService = employmentService;
            this.employmentTypeService = employmentTypeService;
        }

        /// <summary>
        /// Get all Employment
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{employment}],
        ///  total: total number of Employment
        /// }
        /// </remarks>
        /// <returns>Return list of Employment object</returns>
        [HttpGet]
        [Route("get-employments")]
        [Authorize(Roles = Roles.User)]
        public  IHttpActionResult GetEmployments()
        {
            List<EmploymentModel> models = employmentService.GetEmployments();
            string expriance =  employmentService.GetExperiance();

            return Ok(new ResponseMessage<object>()
            {
                Result = new
                {
                     Employments = models,
                    TotalExperiance = expriance
                }
            });

        }

        /// <summary>
        /// Get Employmen by Id 
        /// </summary>
        /// <param name="employmentId">employmentId</param>
        /// <returns>Return a single instance of Employmen</returns>
        [HttpGet]
        [Route("get-employment")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetEmployment(int employmentId)
        {
            EmploymentViewModel model = new EmploymentViewModel();
            model.EmploymentTypes = await employmentTypeService.GetEmploymentTypeSelectModels();
            model.Employment = await employmentService.GetEmployment(employmentId);
            return Ok(new ResponseMessage<EmploymentViewModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Employment
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {employment} 
        /// }
        /// </remarks>
        /// <param name="model">Employment</param>
        /// <returns>
        /// a single Employment object
        /// </returns>
        [HttpPost]
        [Route("save-employment")]
        [Authorize(Roles = Roles.User)]
        [ModelValidation]
        public async Task<IHttpActionResult> SaveEmployment([FromBody] EmploymentModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<EmploymentModel>()
            {
                Result = await employmentService.SaveEmployment(0, model)
            });
        }

        /// <summary>
        /// Update Employment
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {employment} 
        /// }
        /// </remarks>
        /// <param name="employmentId">employmentId</param>
        /// <param name="model">Employment</param>
        /// <returns>A newly created Employment</returns>
        /// <response code="201">Returns the updated Employment</response>
        /// <response code="400">If the Employment is null</response> 
        [HttpPut]
        [Route("update-employment/{employmentId}")]
        [Authorize(Roles = Roles.User)]
        [ModelValidation]
        public async Task<IHttpActionResult> UpdateEmployment(int employmentId, [FromBody] EmploymentModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<EmploymentModel>()
            {
                Result = await employmentService.SaveEmployment(employmentId, model)
            });
        }

        /// <summary>
        /// Delete a Employment
        /// </summary>
        /// <param name="employmentId">employmentId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-employment/{employmentId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> DeleteEmployment(int employmentId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await employmentService.DeleteEmployment(employmentId)
            });
        }
    }
}
