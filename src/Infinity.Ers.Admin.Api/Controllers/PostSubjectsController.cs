using Infinity.Ers.Admin.Api.Models;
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
    /// PostSubject API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.PostSubjects)]
    [EnableCors("*", "*", "*")]
    public class PostSubjectsController : BaseController
    {
        private readonly IPostSubjectService _postSubjectService;
        private readonly IPostService _postService;
        private readonly ISubjectService _subjectService;
        /// <summary>
        /// PostSubjectsController constructor with IPostSubjectService,IPostService,ISubjectService
        /// </summary>
        /// <param name="postSubjectService">Instance of IPostSubjectService</param>
        ///  <param name="postService">Instance of IPostService</param>
        /// <param name="subjectService">Instance of ISubjectService</param>
        public PostSubjectsController(IPostSubjectService postSubjectService, IPostService postService, ISubjectService subjectService)
        {
            _postSubjectService = postSubjectService;
            _postService = postService;
            _subjectService = subjectService;
        }

        /// <summary>
        /// Get all PostSubject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{postSubject}],
        ///  total: total number of PostSubject
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of PostSubject object</returns>
        [HttpGet]
        [Route("get-post-subjects")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetPostSubjects(int ps, int pn, int postId, string qs)
        {
            int total = 0;
            List<PostSubjectModel> postSubjects = _postSubjectService.GetPostSubjects(ps, pn, qs, postId, out total);
            PostSubjectViewModel model = new PostSubjectViewModel();
            model.PostSubjects = postSubjects;
            model.Post = _postService.GetPostById(postId);
            model.PostSubject = new PostSubjectModel() { PostId = postId };
            return Ok(new ResponseMessage<PostSubjectViewModel>()
            {
                Result = model,
                Total = total
            });
        }


        /// <summary>
        /// Get PostSubject by Id 
        /// </summary>
        /// <param name="postSubjectId">postSubjectId</param>
        /// <returns>Return a single instance of PostSubject</returns>
        [HttpGet]
        [Route("get-post-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetPostSubject(int postSubjectId)
        {
            PostSubjectModel model = await _postSubjectService.GetPostSubject(postSubjectId);
            return Ok(new ResponseMessage<PostSubjectModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save PostSubject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postSubject} 
        /// }
        /// </remarks>
        /// <param name="model">PostSubject</param>
        /// <returns>
        /// a single of PostSubject object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-post-subject")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SavePostSubject([FromBody] PostSubjectModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<PostSubjectModel>()
            {
                Result = await _postSubjectService.SavePostSubject(0, model)
            });
        }

        /// <summary>
        /// Update PostSubject
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {postSubject} 
        /// }
        /// </remarks>
        /// <param name="postSubjectId">postSubjectId</param>
        /// <param name="model">PostSubject</param>
        /// <returns>A newly created PostSubject</returns>
        /// <response code="201">Returns the updated PostSubject</response>
        /// <response code="400">If the PostSubject is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-post-subject/{postSubjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdatePostSubject(int postSubjectId, [FromBody] PostSubjectModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<PostSubjectModel>()
            {
                Result = await _postSubjectService.SavePostSubject(postSubjectId, model)
            });
        }

        /// <summary>
        /// Delete a PostSubject
        /// </summary>
        /// <param name="postSubjectId">postSubjectId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-post-subject/{postSubjectId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeletePostSubject(int postSubjectId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _postSubjectService.DeletePostSubject(postSubjectId)
            });
        }

        /// <summary>
        /// Get Subjects by searchKey
        /// </summary>
        /// <returns>Return list of Subject object that matches with search key</returns>
        [HttpGet]
        [Route("filter-subjects")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> FilterSubjects(string searchStr)
        {
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = await _subjectService.FilterSubjects(searchStr)
            });
        }

    }
}
