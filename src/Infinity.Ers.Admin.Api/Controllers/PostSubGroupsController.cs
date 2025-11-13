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
    /// PostSubGroup API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.PostSubGroups)]
    [EnableCors("*", "*", "*")]
    public class PostSubGroupsController : BaseController
    {
        private readonly IPostSubGroupService _postSubGroupService;
        private readonly IPostGroupService _postGroupService;
        /// <summary>
        /// PostSubGroupsController constructor with IPostSubGroupService,IPostGroupService
        /// </summary>
        /// <param name="postSubGroupTypeService">Instance of IPostSubGroupService</param>
        ///  <param name="postGroupService">Instance of IPostGroupService</param>
        public PostSubGroupsController(IPostSubGroupService postSubGroupTypeService, IPostGroupService postGroupService)
        {
            this._postSubGroupService = postSubGroupTypeService;
            this._postGroupService = postGroupService;
        }

        /// <summary>
        /// Get all PosSubtGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{posSubtGroup}],
        ///  total: total number of Gender
        /// }
        /// </remarks>
        /// <param name="pageSize">Represents number of page size</param>
        /// <param name="pageNumber">Represents number of page number</param>
        /// <param name="searchText">Represents searching key</param>
        /// <returns>Return list of PosSubtGroup object</returns>
        [HttpGet]
        [Route("get-post-sub-groups")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetPosSubtGroups(int pageSize, int pageNumber, string searchText)
        {
            int total = 0;
            List<PostSubGroupModel> postSubGroups = _postSubGroupService.GetPostSubGroups(pageSize, pageNumber, searchText, out total);
            return Ok(new ResponseMessage<List<PostSubGroupModel>>()
            {
                Result = postSubGroups,
                Total = total
            });
        }

        /// <summary>
        /// Get PostSubGroup by Id 
        /// </summary>
        /// <param name="postSubGroupId">postSubGroupId</param>
        /// <returns>Return a single instance of PostSubGroup</returns>
        [HttpGet]
        [Route("get-post-sub-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetPostSubGroup(int postSubGroupId)
        {
            PostSubGroupViewModel model = new PostSubGroupViewModel();
            PostSubGroupModel postSubGroup = await _postSubGroupService.GetPostSubGroup(postSubGroupId);
            model.PostSubGroup = postSubGroup;
            model.PostGroups =await _postGroupService.GetPostgroupSelectModels();
            return Ok(new ResponseMessage<PostSubGroupViewModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save PostSubGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postSubGroup} 
        /// }
        /// </remarks>
        /// <param name="model">PostSubGroup</param>
        /// <returns>
        /// a single of PostSubGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-post-sub-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SavePostSubGroup([FromBody] PostSubGroupModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<PostSubGroupModel>
            {
                Result = await _postSubGroupService.SavePostSubGroup(0, model)
            });
        }

        /// <summary>
        /// Update PostSubGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postSubGroup} 
        /// }
        /// </remarks>
        /// <param name="postSubGroupId">postSubGroupId</param>
        /// <param name="model">PostSubGroup</param>
        /// <returns>A newly created PostSubGroup</returns>
        /// <response code="201">Returns the updated PostSubGroup</response>
        /// <response code="400">If the PostSubGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-post-sub-group/{postSubGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdatePostSubGroup(int postSubGroupId, [FromBody] PostSubGroupModel model)
        {

            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<PostSubGroupModel>
            {
                Result = await _postSubGroupService.SavePostSubGroup(postSubGroupId, model)

            });
        }

        /// <summary>
        /// Delete a PostSubGroup
        /// </summary>
        /// <param name="postSubGroupId">postSubGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-post-sub-group/{postSubGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeletePostSubGroup(int postSubGroupId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _postSubGroupService.DeletePostSubGroup(postSubGroupId)
            });
        }
    }
}
