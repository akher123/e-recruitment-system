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
    /// PostGroup API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.PostGroups)]
    [EnableCors("*", "*", "*")]
    public class PostGroupsController:BaseController
    {
        private readonly IPostGroupService _postGroupService;
        private readonly ICadreTypeService _cadreTypeService;
        /// <summary>
        /// PostGroupsController constructor with IPostGroupService,ICadreTypeService
        /// </summary>
        /// <param name="postGroupTypeService">Instance of IPostGroupService</param>
        /// <param name="cadreTypeService">Instance of ICadreTypeService</param>

        public PostGroupsController(IPostGroupService postGroupTypeService, ICadreTypeService cadreTypeService)
        {
           _postGroupService = postGroupTypeService;
           _cadreTypeService = cadreTypeService;
        }

        /// <summary>
        /// Get all PostGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{postGroup}],
        ///  total: total number of PostGroup
        /// }
        /// </remarks>
        /// <param name="pageSize">Represents number of page size</param>
        /// <param name="pageNumber">Represents number of page number</param>
        /// <param name="searchText">Represents searching key</param>
        /// <returns>Return list of PostGroup object</returns>
        [HttpGet]
        [Route("get-post-groups")]
        [Authorize(Roles= Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetPostGroups(int pageSize, int pageNumber,string searchText)
        {
            int total = 0;
            List<PostGroupModel> postgroups = _postGroupService.GetPostGroups(pageSize, pageNumber, searchText, out total);
            return Ok(new ResponseMessage<List<PostGroupModel>>()
            {
                Result = postgroups,
                Total = total
            });
        }
        
        /// <summary>
        /// Get PostGroup by Id 
        /// </summary>
        /// <param name="postGroupId">postGroupId</param>
        /// <returns>Return a single instance of PostGroup</returns>
        [HttpGet]
        [Route("get-post-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetPostGroup(int postGroupId)
        {
            PostGroupViewModel model = new PostGroupViewModel();
            model.PostGroup = await _postGroupService.GetPostGroup(postGroupId);
            model.CadreTypes = await _cadreTypeService.GetCadreTypesSelectModel();
            return Ok(new ResponseMessage<PostGroupViewModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save PostGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postGroup} 
        /// }
        /// </remarks>
        /// <param name="model">PostGroup</param>
        /// <returns>
        /// a single PostGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-post-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SavePostGroup([FromBody] PostGroupModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<PostGroupModel>
            {
                Result = await _postGroupService.SavePostGroup(0, model)
            });
        }


        /// <summary>
        /// Update PostGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postGroup} 
        /// }
        /// </remarks>
        /// <param name="postGroupId">postGroupId</param>
        /// <param name="model">PostGroup</param>
        /// <returns>A newly created PostGroup</returns>
        /// <response code="201">Returns the updated PostGroup</response>
        /// <response code="400">If the PostGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-post-group/{postGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdatePostGroup(int postGroupId, [FromBody] PostGroupModel model)
        {

            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<PostGroupModel>
            {
                Result = await _postGroupService.SavePostGroup(postGroupId, model)

            });
        }

        /// <summary>
        /// Delete a PostGroup
        /// </summary>
        /// <param name="postGroupId">postGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-post-group/{postGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeletePostGroup(int postGroupId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _postGroupService.DeletePostGroup(postGroupId)
            });
        }

    }
}
