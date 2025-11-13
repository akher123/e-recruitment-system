
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{ /// <summary>
  /// Designation API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.Designations)]
    [EnableCors("*","*","*")]
    public class DesignationsController:BaseController
    {
        private readonly IDesignationService designationService;
        /// <summary>
        /// DesignationsController constructor with IDesignationService
        /// </summary>
        /// <param name="designationService">Instance of IDesignationService</param>
        public DesignationsController(IDesignationService designationService)
        {
            this.designationService = designationService;
        }

        /// <summary>
        /// Get all Designation
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{designation}],
        ///  total: total number of Designation
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Designation object</returns>
        [HttpGet]
        [Route("get-designations")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetDesignations(int ps, int pn, string qs)
        {
            int total = 0;
            List<DesignationModel> models = designationService.GetDesignations(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<DesignationModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get Designation by Id 
        /// </summary>
        /// <param name="designationId">designationId</param>
        /// <returns>Return a single instance of Designation</returns>
        [HttpGet]
        [Route("get-designation")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDesignation(int designationId)
        {
            DesignationModel model = await designationService.GetDesignation(designationId);
            return Ok(new ResponseMessage<DesignationModel>
            {
                Result = model
            });
        }
        /// <summary>
        /// Save Designation
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {designation} 
        /// }
        /// </remarks>
        /// <param name="model">Designation</param>
        /// <returns>
        /// a single Designation object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-designation")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveDesignation([FromBody] DesignationModel model)
        {
            return Ok(new ResponseMessage<DesignationModel>
            {
                Result = await designationService.SaveDesignation(0, model)
            });
        }
        /// <summary>
        /// Update Designation
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {designation} 
        /// }
        /// </remarks>
        /// <param name="designationId">designationId</param>
        /// <param name="model">Designation</param>
        /// <returns>A newly created Designation</returns>
        /// <response code="201">Returns the updated Designation</response>
        /// <response code="400">If the Designation is null</response> 
        [HttpPut]
        [Route("update-designation/{designationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateDesignation(int designationId, [FromBody] DesignationModel model)
        {
            return Ok(new ResponseMessage<DesignationModel>
            {
                Result = await designationService.SaveDesignation(designationId, model)

            });
        }
        /// <summary>
        /// Delete a Designation
        /// </summary>
        /// <param name="designationId">designationId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-designation/{designationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteDesignation(int designationId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await designationService.DeleteDesignation(designationId)
            });
        }
    }
}