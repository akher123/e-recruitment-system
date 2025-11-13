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
{  /// <summary>
   /// FaqQuestion API Controller
   /// </summary>
    [RoutePrefix(AdminRoutePrefix.FaqQuestions)]
    [EnableCors("*", "*", "*")]
    public class FaqQuestionsController : BaseController
    {
        private readonly IFaqQuestionService faqQuestionService;
        /// <summary>
        /// FaqQuestionsController constructor with IFaqQuestionService
        /// </summary>
        /// <param name="faqQuestionService">Instance of IFaqQuestionService</param>
        public FaqQuestionsController(IFaqQuestionService faqQuestionService)
        {
            this.faqQuestionService = faqQuestionService;
        }
        /// <summary>
        /// Get all FaqQuestion
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{faqQuestion}],
        ///  total: total number of FaqQuestion
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of FaqQuestion object</returns>
        [HttpGet]
        [Route("get-faq-questions")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFaqQuestions(int ps, int pn, string qs)
        {
            int total = 0;
            List<FaqQuestionModel> models = faqQuestionService.GetFaqQuestions(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<FaqQuestionModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /**
         * <summary>
         * Get FaqQuestion by Id 
         *  </summary>
         *  <param name="faqQuestionId">faqQuestionId</param>
         *  <returns>Return a single instance of FaqQuestion</returns>    
         */

        [HttpGet]
        [Route("get-faq-question")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetFaqQuestion(int faqQuestionId)
        {
            FaqQuestionModel model = await faqQuestionService.GetFaqQuestion(faqQuestionId);
            return Ok(new ResponseMessage<FaqQuestionModel>()
            {
                Result = model
            });
        }

        /**
        * <summary>
        * Save FaqQuestion
        * </summary>
        * <remarks>
        * response data:
        * {
        *  isError:true/false,
        *  message:"error message",
        *  result: {faqQuestion} 
        * }
        * </remarks>
        * <param name="model">FaqQuestion</param>
        * <returns>
        * a single FaqQuestion object
        * </returns>
        **/
        [HttpPost]
        [ModelValidation]
        [Route("save-faq-question")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveFaqQuestion([FromBody] FaqQuestionModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<FaqQuestionModel>()
            {
                Result = await faqQuestionService.SaveFaqQuestion(0, model)
            });
        }

        /// <summary>
        /// Update FaqQuestion
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {faqQuestion} 
        /// }
        /// </remarks>
        /// <param name="faqQuestionId">faqQuestionId</param>
        /// <param name="model">FaqQuestion</param>
        /// <returns>A newly created FaqQuestion</returns>
        /// <response code="201">Returns the updated FaqQuestion</response>
        /// <response code="400">If the FaqQuestion is null</response> 
        [HttpPut]
        [Route("update-faq-question/{faqQuestionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateFaqQuestion(int faqQuestionId, [FromBody] FaqQuestionModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<FaqQuestionModel>()
            {
                Result = await faqQuestionService.SaveFaqQuestion(faqQuestionId, model)
            });
        }

        /// <summary>
        /// Delete a FaqQuestion
        /// </summary>
        /// <param name="faqQuestionId">faqQuestionId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-faq-question/{faqQuestionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteFaqQuestion(int faqQuestionId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await faqQuestionService.DeleteFaqQuestion(faqQuestionId)
            });
        }

    }
}
