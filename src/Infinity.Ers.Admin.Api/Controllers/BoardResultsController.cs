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
    [RoutePrefix(AdminRoutePrefix.BoardResult)]
    [EnableCors("*", "*", "*")]
    public class BoardResultsController:BaseController
    {
        private readonly IBoardResultService boardResultService;
        public BoardResultsController(IBoardResultService boardResultService)
        {
            this.boardResultService = boardResultService;
        }

        [HttpGet]
        [Route("get-board-results")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetBoardResults()
        {
            int total = 0;
            List<BoardResultModel> models = boardResultService.GetBoardResults();
            return Ok(new ResponseMessage<List<BoardResultModel>>()
            {
                Result = models,
                Total = total
            });
        }

        [HttpGet]
        [ModelValidation]
        [Route("get-board-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetBoardResult(int boardResultId)
        {

            BoardResultViewModel vm = new BoardResultViewModel();
            vm.BoardResult = await boardResultService.GetBoardResult(boardResultId);
            return Ok(new ResponseMessage<BoardResultViewModel>()
            {
                Result = vm

            });
        }

        [HttpPost]
        [ModelValidation]
        [Route("save-board-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveBoardResult([FromBody]BoardResultModel model)
        {
            return Ok(new ResponseMessage<BoardResultModel>()
            {
                Result = await boardResultService.SaveBoardResult(0, model)
            });
        }

        [HttpPut]
        [ModelValidation]
        [Route("update-board-result/{boardResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateBoardResult(int boardResultId,[FromBody]BoardResultModel model)
        {
            return Ok(new ResponseMessage<BoardResultModel>()
            {
                Result = await boardResultService.SaveBoardResult(boardResultId, model)
            });
        }

        [HttpPost]
        [Route("check-applicant-information")]
        [AllowAnonymous]
        public IHttpActionResult CheckApplicantSSCInformation([FromBody]EducationBoardResult model)
        {
            BoardResultModel boardResult = boardResultService.CheckApplicantSSCInformation(model);
            return Ok(new ResponseMessage<BoardResultModel>
            {
                Result = boardResult
            });
        }

        [HttpDelete]
        [Route("delete-board-result/{boardResultId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteBoardResult(int boardResultId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await boardResultService.DeleteBoardResult(boardResultId)
            });
        }
    }
}
