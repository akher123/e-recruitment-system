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
    /// FreedomFighter API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.FreedomFighters)]
    [EnableCors("*", "*", "*")]
    public class FreedomFightersController : BaseController
    {
        private readonly IFreedomFighterService _freedomFighterService;
        /// <summary>
        /// FreedomFightersController constructor with IFreedomFighterService
        /// </summary>
        /// <param name="freedomFighterService">Instance of IFreedomFighterService</param>
        public FreedomFightersController(IFreedomFighterService freedomFighterService)
        {
            _freedomFighterService = freedomFighterService;
        }

        /// <summary>
        /// Get all FreedomFighter
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{freedomFighter}],
        ///  total: total number of FreedomFighter
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of FreedomFighter object</returns>
        [HttpGet]
        [Route("get-freedom-fighters")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFreedomFighters(int ps, int pn,string qs) {
            int total = 0;
            List<FreedomFighterModel> models = _freedomFighterService.GetFreedomFighters(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<FreedomFighterModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get FreedomFighter by Id 
        /// </summary>
        /// <param name="freedomFighterId">freedomFighterId</param>
        /// <returns>Return a single instance of FreedomFighter</returns>
        [HttpGet]
        [Route("get-freedom-fighter")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetFreedomFighter(int freedomFighterId)
        {
            FreedomFighterModel model = await _freedomFighterService.GetFreedomFighter(freedomFighterId);
            return Ok(new ResponseMessage<FreedomFighterModel>()
            {
                Result = model

            });
        }

        /// <summary>
        /// Save FreedomFighter
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {freedomFighter} 
        /// }
        /// </remarks>
        /// <param name="model">FreedomFighter</param>
        /// <returns>
        /// a single FreedomFighter object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-freedom-fighter")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveFreedomFighter([FromBody]FreedomFighterModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<FreedomFighterModel>()
            {
                Result = await _freedomFighterService.SaveFreedomFighter(0, model)
            });
        }

        /// <summary>
        /// Update FreedomFighter
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {freedomFighter} 
        /// }
        /// </remarks>
        /// <param name="freedomFighterId">freedomFighterId</param>
        /// <param name="model">FreedomFighter</param>
        /// <returns>A newly created FreedomFighter</returns>
        /// <response code="201">Returns the updated FreedomFighter</response>
        /// <response code="400">If the FreedomFighter is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-freedom-fighter/{freedomFighterId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateFreedomFighter(int freedomFighterId, [FromBody]FreedomFighterModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<FreedomFighterModel>()
            {
                Result = await _freedomFighterService.SaveFreedomFighter(freedomFighterId, model)
            });
        }

        /// <summary>
        /// Delete a FreedomFighter
        /// </summary>
        /// <param name="freedomFighterId">freedomFighterId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-freedom-fighter/{freedomFighterId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteFreedomFighter(int freedomFighterId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _freedomFighterService.DeleteFreedomFighter(freedomFighterId)
            });
        }
    }
}
