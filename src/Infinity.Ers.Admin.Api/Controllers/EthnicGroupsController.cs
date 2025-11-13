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
    /// EthnicGroup API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.EthnicGroups)]
    [EnableCors("*", "*", "*")]
    public class EthnicGroupsController : BaseController
    {
        private readonly IEthnicGroupService _ethnicGroupService;
        /// <summary>
        /// EthnicGroupsController constructor with IEthnicGroupService
        /// </summary>
        /// <param name="ethnicGroupService">Instance of IEthnicGroupService</param>
        public EthnicGroupsController(IEthnicGroupService ethnicGroupService)
        {
            _ethnicGroupService = ethnicGroupService;
        }

        /// <summary>
        /// Get all EthnicGroups
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{ethnicGroup}],
        ///  total: total number of ethnicGroups
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-ethnic-groups")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetEthnicGroups(int ps, int pn,string qs)
        {
            int total = 0;
            List<EthnicGroupModel> models = _ethnicGroupService.GetEthnicGroups(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<EthnicGroupModel>>()
            {
                Result = models,
                Total = total
            });

        }
        /// <summary>
        /// Get Blood Group by Id 
        /// </summary>
        /// <param name="ethnicGroupId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-ethnic-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetEthnicGroup(int ethnicGroupId)
        {
            EthnicGroupModel model = await _ethnicGroupService.GetEthnicGroup(ethnicGroupId);
            return Ok(new ResponseMessage<EthnicGroupModel>()
            {
                Result = model

            });
        }
        /// <summary>
        /// Save EthnicGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {ethnicGroup} 
        /// }
        /// </remarks>
        /// <param name="model">EthnicGroup</param>
        /// <returns>
        /// a single EthnicGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-ethnic-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveEthnicGroup([FromBody]EthnicGroupModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<EthnicGroupModel>()
            {
                Result = await _ethnicGroupService.SaveEthnicGroup(0, model)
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
        /// <param name="ethnicGroupId">ethnicGroupId</param>
        /// <param name="model">EthnicGroup</param>
        /// <returns>A newly created EthnicGroup</returns>
        /// <response code="201">Returns the updated EthnicGroup</response>
        /// <response code="400">If the EthnicGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-ethnic-group/{ethnicGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateEthnicGroup(int ethnicGroupId, [FromBody]EthnicGroupModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<EthnicGroupModel>()
            {
                Result = await _ethnicGroupService.SaveEthnicGroup(ethnicGroupId,model)
            });
        }
        /// <summary>
        /// Delete a EthnicGroup
        /// </summary>
        /// <param name="ethnicGroupId">ethnicGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-ethnic-group/{ethnicGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteEthnicGroup(int ethnicGroupId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _ethnicGroupService.DeleteEthnicGroup(ethnicGroupId)
            });
        }
    }
}
