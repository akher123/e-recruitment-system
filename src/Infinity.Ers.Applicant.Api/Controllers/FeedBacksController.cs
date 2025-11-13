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

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// FeedBacks API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.FeedBacks)]
    [EnableCors("*", "*", "*")]
    public class FeedBacksController : BaseController
    {
        private readonly IFeedBackService feedBackService;
        /// <summary>
        /// FeedBacksController constructor with IFeedBackService
        /// </summary>
        /// <param name="feedBackService">Instance of IFeedBackService</param>

        public FeedBacksController(IFeedBackService feedBackService)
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
        /// <returns>Return list of FeedBack object</returns>
        [HttpGet]
        [Route("get-feed-backs")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetFeedBacks()
        {
            List<FeedBackModel> models = feedBackService.GetFeedBacks();
            return Ok(new ResponseMessage<List<FeedBackModel>>()
            {
                Result = models
            });
        }

        /// <summary>
        /// Save FeedBack
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {feedBack} 
        /// }
        /// </remarks>
        /// <param name="model">FeedBack</param>
        /// <returns>
        /// a single FeedBack object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-feed-back")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult SaveFeedBack(FeedBackModel model)
        {
            model.MsgFromId = base.UserId;
            List<FeedBackModel> models = feedBackService.SaveFeedBack(model);
            return Ok(new ResponseMessage<List<FeedBackModel>>()
            {
                Result = models
            });
        }
    }
}
