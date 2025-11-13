using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{   /// <summary>
    /// FaqAnswers API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.FaqAnswers)]
    [EnableCors("*", "*", "*")]
    public class FaqAnswersController : BaseController
    {
        private readonly IFaqAnswerService faqAnswerService;
        private readonly IFaqQuestionService faqQuestionService;
        /// <summary>
        /// FaqAnswersController constructor with IFaqAnswerService
        /// </summary>
        /// <param name="faqAnswerService">Instance of IFaqAnswerService</param>
        /// <param name="faqQuestionService">Instance of IFaqQuestionService</param>
        public FaqAnswersController(IFaqQuestionService faqQuestionService, IFaqAnswerService faqAnswerService)
        {
            this.faqQuestionService = faqQuestionService;
            this.faqAnswerService = faqAnswerService;
        }

        /// <summary>
        /// Get all FaqAnswer
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{faqAnswer}],
        ///  total: total number of FaqAnswer
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of FaqAnswer object</returns>
        [HttpGet]
        [Route("get-faq-answers")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFaqAnswers(int ps, int pn, string qs)
        {
            int total = 0;
            List<FaqAnswerModel> models = faqAnswerService.GetFaqAnswers(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<FaqAnswerModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get FaqAnswer by Id 
        /// </summary>
        /// <param name="faqAnswerId">faqAnswerId</param>
        /// <returns>Return a single instance of FaqAnswer</returns>
        [HttpGet]
        [Route("get-faq-answer")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetFaqAnswer(int faqAnswerId)
        {
            FaqAnswerViewModel vm = new FaqAnswerViewModel();
            vm.FaqAnswer = await faqAnswerService.GetFaqAnswer(faqAnswerId);
            vm.Questions = faqQuestionService.GetFaqQuestionSelectModel();
            return Ok(new ResponseMessage<FaqAnswerViewModel>()
            {
                Result = vm
            });
        }
        /// <summary>
        /// Save FaqAnswer
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {faqAnswer} 
        /// }
        /// </remarks>
        /// <param name="model">FaqAnswer</param>
        /// <returns>
        /// a single FaqAnswer object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-faq-answer")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveFaqQuestion([FromBody] FaqAnswerModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<FaqAnswerModel>()
            {
                Result = await faqAnswerService.SaveFaqAnswer(0, model)
            });
        }
        /// <summary>
        /// Update FaqAnswer
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {faqAnswer} 
        /// }
        /// </remarks>
        /// <param name="faqAnswerId">faqAnswerId</param>
        /// <param name="model">FaqAnswer</param>
        /// <returns>A newly created FaqAnswer</returns>
        /// <response code="201">Returns the updated FaqAnswer</response>
        /// <response code="400">If the FaqAnswer is null</response> 

        [HttpPut]
        [Route("update-faq-answer/{faqAnswerId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateFaqAnswer(int faqAnswerId, [FromBody] FaqAnswerModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<FaqAnswerModel>()
            {
                Result = await faqAnswerService.SaveFaqAnswer(faqAnswerId, model)
            });
        }
        /// <summary>
        /// Delete a FaqAnswer
        /// </summary>
        /// <param name="faqAnswerId">faqAnswerId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        [HttpDelete]
        [Route("delete-faq-answer/{faqAnswerId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteFaqAnswer(int faqAnswerId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await faqAnswerService.DeleteFaqAnswer(faqAnswerId)
            });
        }
    }
}
