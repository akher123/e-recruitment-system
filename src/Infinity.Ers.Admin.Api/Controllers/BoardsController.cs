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
    /// Board API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Boards)]
    [EnableCors("*", "*", "*")]
    public class BoardsController : BaseController
    {
       
        private readonly IBoardService _boardService;
        /// <summary>
        /// BoardsController constructor with IBoardService
        /// </summary>
        /// <param name="boardService">Instance of IBoardService</param>
        public BoardsController(IBoardService boardService)
        {
            _boardService = boardService;
        }

        /// <summary>
        /// Retrive the Collection of Board 
        /// </summary>
        /// <param name="ps">Represent number of page size</param>
        /// <param name="pn">Represent number of page number</param>
        /// <param name="qs">Represent query string</param>
        /// <returns>Return List of Boards</returns>

        [HttpGet]
        [Route("get-boards")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetBoards(int ps, int pn, string qs)
        {
            int total = 0;
            List<BoardModel> models = _boardService.GetBoards(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<BoardModel>>()
            {
                Result = models,
                Total = total
            });

        }
        /// <summary>
        /// Retrive Board by specific boardId
        /// </summary>
        /// <param name="boardId">boardId</param>
        /// <returns>Return a single instance of Board</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-board")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetBoard(int boardId)
        {
            BoardModel model = await _boardService.GetBoard(boardId);
            return Ok(new ResponseMessage<BoardModel>()
            {
                Result = model

            });
        }
        /// <summary>
        /// Save Board information
        /// </summary>
        /// <remarks>Board Modele Detail</remarks>
        /// <param name="model">Board DataModel</param>
        /// <returns>Return inserted board</returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-board")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveBoard([FromBody]BoardModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<BoardModel>()
            {
                Result = await _boardService.SaveBoard(0, model)
            });
        }

        /// <summary>
        /// Update Board
        /// </summary>
        /// <param name="boardId">boardId</param>
        /// <param name="model">Board Model</param>
        /// <returns>Updated Board </returns>
        [HttpPut]
        [ModelValidation]
        [Route("update-board/{boardId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateBoard(int boardId, [FromBody]BoardModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<BoardModel>()
            {
                Result = await _boardService.SaveBoard(boardId, model)
            });
        }
        /// <summary>
        /// Delete Board By Board Id
        /// </summary>
        /// <param name="boardId">boardId</param>
        /// <returns>Return true or false</returns>
        [HttpDelete]
        [Route("delete-board/{boardId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteBoard(int boardId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _boardService.DeleteBoard(boardId)
            });
        }
    }
}
