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
    /// Post API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Posts)]
    [EnableCors("*", "*", "*")]
    public class PostsController:BaseController
    {
        private readonly IPostService _postService;
        private readonly IPostGroupService _postGroupService;
        private readonly IPostSubGroupService _postSubGroupService;
        private readonly IGradeService _gradeService;
        /// <summary>
        /// PostsController constructor with IPostService,IPostGroupService,IPostSubGroupService,IGradeService
        /// </summary>
        /// <param name="postService">Instance of IPostService</param>
        /// <param name="postGroupService">Instance of IPostGroupService</param>
        /// <param name="postSubGroupService">Instance of IPostSubGroupService</param>
        /// <param name="gradeService">Instance of IGradeService </param>
        public PostsController(IPostService postService, IPostGroupService postGroupService, IPostSubGroupService postSubGroupService, IGradeService gradeService)
        {
            this._postService = postService;
            this._postGroupService = postGroupService;
            this._postSubGroupService = postSubGroupService;
            this._gradeService = gradeService;
        }

        /// <summary>
        /// Get all Post
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{post}],
        ///  total: total number of Post
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Post object</returns>
        [HttpGet]
        [Route("get-posts")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetPosts(int ps, int pn, string qs)
        {
            int total = 0;
            List<PostModel> posts = _postService.GetPosts(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<PostModel>>()
            {
                Result = posts,
                Total = total
            });
        }

        /// <summary>
        /// Get Post by Id 
        /// </summary>
        /// <param name="postId">postId</param>
        /// <returns>Return a single instance of Post</returns>
        [HttpGet]
        [Route("get-post")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetPost(int postId)
        {
            PostViewModel model = new PostViewModel();
            model.Post = await _postService.GetPost(postId); 
            model.PostGroups = await _postGroupService.GetPostgroupSelectModels();
            model.Grades = await _gradeService.GetGradeSelectModel();
            if (model.Post.PostSubGroup!=null&& postId>0)
            {
                model.PostSubGroups = await _postSubGroupService.GetPostSubGroupSelectModels(model.Post.PostSubGroup.PostGroupId);
            }
            else
            {
                model.PostSubGroups = new List<SelectModel>();
            }
           
            return Ok(new ResponseMessage<PostViewModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Post
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {post} 
        /// }
        /// </remarks>
        /// <param name="model">Post</param>
        /// <returns>
        /// a single of Post object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-post")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SavePost([FromBody] PostModel model)
        {
            model.CreateBy = base.UserId;
            return Ok(new ResponseMessage<PostModel>
            {
                Result = await _postService.SavePost(0, model)
            });
        }

        /// <summary>
        /// Update Post
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {post} 
        /// }
        /// </remarks>
        /// <param name="postId">postId</param>
        /// <param name="model">Post</param>
        /// <returns>A newly created Post</returns>
        /// <response code="201">Returns the updated Post</response>
        /// <response code="400">If the Post is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-post/{postId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdatePost(int postId, [FromBody] PostModel model)
        {

            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<PostModel>
            {
                Result = await _postService.SavePost(postId, model)

            });
        }

        /// <summary>
        /// Delete a Post
        /// </summary>
        /// <param name="postId">postId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-post/{postId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeletePost(int postId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _postService.DeletePost(postId)
            });
        }

        /// <summary>
        /// Get Posts by PostGroup to populate in dropdown
        /// </summary>
        /// <param name="postgroupId">postgroupId</param>
        /// <returns>Return list of Post</returns>
        [HttpGet]
        [Route("get-post-sub-group-select-models/{postGroupId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetPostSubGroupSelectModels(int postgroupId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await _postSubGroupService.GetPostSubGroupSelectModels(postgroupId)
            });
        }

       
    }
}
