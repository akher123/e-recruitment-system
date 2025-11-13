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
    /// Memberships API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Memberships)]
    [EnableCors("*", "*", "*")]
    public class MembershipsController : BaseController
    {
        private readonly IMembershipService _membershipService;
        private readonly IOrganizationService _organizationService;
        /// <summary>
        /// MembershipsController constructor with IMembershipService
        /// </summary>
        /// <param name="membershipService">Instance of IMembershipService</param>
        /// <param name="organizationService">Instance of IOrganizationService</param>
        public MembershipsController(IMembershipService membershipService, IOrganizationService organizationService)
        {
            _membershipService = membershipService;
            _organizationService = organizationService;
        }

        /// <summary>
        /// Get all Membership
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{membership}],
        ///  total: total number of Membership
        /// }
        /// </remarks>
        /// <returns>Return list of Membership object</returns>
        [HttpGet]
        [Route("get-memberships")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetMemberships()
        {
            int total = 0;
            List<MembershipModel> models = _membershipService.GetMemberships();
            return Ok(new ResponseMessage<List<MembershipModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Membership by Id 
        /// </summary>
        /// <param name="membershipId">membershipId</param>
        /// <returns>Return a single instance of Membership</returns>
        [HttpGet]
        [Route("get-membership")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetMembership(int membershipId)
        {
            MembershipViewModel model = new MembershipViewModel();
            model.Membership = await _membershipService.GetMembership(membershipId);
            model.Organzations = await _organizationService.GetOrganizationsSelectModel();
            return Ok(new ResponseMessage<MembershipViewModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Membership
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {membership} 
        /// }
        /// </remarks>
        /// <param name="model">Membership</param>
        /// <returns>
        /// a single Membership object
        /// </returns>
        [HttpPost]
        [Route("save-membership")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveMembership([FromBody] MembershipModel model)
        {
            return Ok(new ResponseMessage<MembershipModel>()
            {
                Result = await _membershipService.SaveMembership(0, model)
            });
        }

        /// <summary>
        /// Update Membership
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {membership} 
        /// }
        /// </remarks>
        /// <param name="membershipId">membershipId</param>
        /// <param name="model">MembershipModel</param>
        /// <returns>A newly created Membership</returns>
        /// <response code="201">Returns the updated Membership</response>
        /// <response code="400">If the Membership is null</response> 
        [HttpPut]
        [Route("update-membership/{membershipId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> UpdateMembership(int membershipId, [FromBody] MembershipModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<MembershipModel>()
            {
                Result = await _membershipService.SaveMembership(membershipId, model)
            });
        }

        /// <summary>
        /// Delete a Membership
        /// </summary>
        /// <param name="membershipId">membershipId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-membership/{membershipId}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> DeleteMembership(int membershipId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _membershipService.DeleteMembership(membershipId)
            });
        }
    }
}
