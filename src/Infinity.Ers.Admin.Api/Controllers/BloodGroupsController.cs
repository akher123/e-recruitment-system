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
    /// Blood Group API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.BloodGroups)]
    [EnableCors("*", "*", "*")]
    public class BloodGroupsController : BaseController
    {
        private readonly IBloodGroupService _bloodGroupService;
        /// <summary>
        /// BloodGroupsController constructor with IBloodGroupService
        /// </summary>
        /// <param name="bloodGroupService">Instance of IBloodGroupService</param>
        public BloodGroupsController(IBloodGroupService bloodGroupService)
        {
            _bloodGroupService = bloodGroupService;
        }

        /// <summary>
        /// Get all Blood Groups
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{blood group}],
        ///  total: total number of blood groups
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of BloodGroup object</returns>
        [HttpGet]
        [Route("get-blood-groups")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetBloodGroups(int ps, int pn, string qs)
        {
            int total = 0;
            List<BloodGroupModel> models = _bloodGroupService.GetBloodGroups(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<BloodGroupModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get Blood Group by Id 
        /// </summary>
        /// <param name="bloodGroupId">bloodGroupId</param>
        /// <returns>Return a single instance of BloodGroup</returns>
        [HttpGet]
        [Route("get-blood-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetBloodGroup(int bloodGroupId)
        {
            BloodGroupModel model = await _bloodGroupService.GetBloodGroup(bloodGroupId);
            return Ok(new ResponseMessage<BloodGroupModel>()
            {
                Result = model
            });
        }
        /// <summary>
        /// Save BloodGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {blood group} 
        /// }
        /// </remarks>
        /// <param name="model">BloodGroup</param>
        /// <returns>
        /// a single BloodGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-blood-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveBloodGroup([FromBody] BloodGroupModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<BloodGroupModel>()
            {
                Result = await _bloodGroupService.SaveBloodGroup(0, model)
            });
        }
        /// <summary>
        /// Update BloodGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {blood group} 
        /// }
        /// </remarks>
        /// <param name="bloodGroupId">bloodGroupId</param>
        /// <param name="model">BloodGroup</param>
        /// <returns>A newly created BloodGroup</returns>
        /// <response code="201">Returns the updated BloodGroup</response>
        /// <response code="400">If the BloodGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-blood-group/{bloodGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateBloodGroup(int bloodGroupId, [FromBody] BloodGroupModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<BloodGroupModel>()
            {
                Result = await _bloodGroupService.SaveBloodGroup(bloodGroupId, model)
            });
        }
        /// <summary>
        /// Delete a BloodGroup
        /// </summary>
        /// <param name="bloodGroupId">bloodGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-blood-group/{bloodGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteBloodGroup(int bloodGroupId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _bloodGroupService.DeleteBloodGroup(bloodGroupId)
            });
        }
    }
}
