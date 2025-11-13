using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api;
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
    /// AdminFeedBacksController API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.FeedBacks)]
    [EnableCors("*", "*", "*")]
    public class AdminFeedBacksController : BaseController
    {

        private readonly IFeedBackService feedBackService;
        /// <summary>
        /// AdminFeedBacksController constructor with IFeedBackService
        /// </summary>
        /// <param name="feedBackService">Instance of IFeedBackService</param>
        public AdminFeedBacksController(IFeedBackService feedBackService)
        {
            this.feedBackService = feedBackService;
        }

        /// <summary>
        /// Get all FeedBack
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{feedBack}],
        ///  total: total number of FeedBack
        /// }
        /// </remarks>
        /// <returns>Return list FeedBack object</returns>
        [HttpGet]
        [Route("get-user-feed-backs")]
        [AllowAnonymous]
        //[Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFeedBacks()
        {
            List<FeedBackModel> models = feedBackService.GetUserFeedBacks();
            return Ok(new ResponseMessage<List<FeedBackModel>>()
            {
                Result = models
            });
        }
    }
}
