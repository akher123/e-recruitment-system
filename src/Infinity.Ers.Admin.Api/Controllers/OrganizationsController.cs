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
    /// Organization API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Organizations)]
    [EnableCors("*", "*", "*")]
    public class OrganizationsController:BaseController
    {
        private readonly IOrganizationService _organizationService;
        /// <summary>
        /// OrganizationsController constructor with IOrganizationService
        /// </summary>
        /// <param name="organizationService">Instance of IOrganizationService</param>
        public OrganizationsController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        /// <summary>
        /// Get all Organization
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{organization}],
        ///  total: total number of Organization
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Organization object</returns>
        [HttpGet]
        [Route("get-organizations")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetOrganizations(int ps, int pn, string qs)
        {
            int total = 0;
            List<OrganizationModel> models = _organizationService.GetOrganizations(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<OrganizationModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Organization by Id 
        /// </summary>
        /// <param name="organizationId">organizationId</param>
        /// <returns>Return a single instance of organization</returns>
        [HttpGet]
        [Route("get-organization")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetOrganization(int organizationId)
        {
            OrganizationModel model = await _organizationService.GetOrganization(organizationId);
            return Ok(new ResponseMessage<OrganizationModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Organization
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {organization} 
        /// }
        /// </remarks>
        /// <param name="model">Organization</param>
        /// <returns>
        /// a single Organization object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-organization")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveOrganization([FromBody] OrganizationModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<OrganizationModel>()
            {
                Result = await _organizationService.SaveOrganization(0, model)
            });
        }

        /// <summary>
        /// Update Organization
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {organization} 
        /// }
        /// </remarks>
        /// <param name="organizationId">organizationId</param>
        /// <param name="model">Organization</param>
        /// <returns>A newly created Organization</returns>
        /// <response code="201">Returns the updated Organization</response>
        /// <response code="400">If the Organization is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-organization/{organizationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateOrganization(int organizationId, [FromBody] OrganizationModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<OrganizationModel>()
            {
                Result = await _organizationService.SaveOrganization(organizationId, model)
            });
        }
        /// <summary>
        /// Delete a Organization
        /// </summary>
        /// <param name="organizationId">organizationId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-organization/{organizationId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteOrganization(int organizationId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _organizationService.DeleteOrganization(organizationId)
            });
        }
    }
}
