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
    /// Handicapped API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Handicappeds)]
    [EnableCors("*", "*", "*")]
    public class HandicappedsController : BaseController
    {
        private readonly IHandicappedService _handicappedService;
        /// <summary>
        /// HandicappedsController constructor with IHandicappedService
        /// </summary>
        /// <param name="handicappedService">Instance of IHandicappedService</param>
        public HandicappedsController(IHandicappedService handicappedService)
        {
            _handicappedService = handicappedService;
        }


        /// <summary>
        /// Get all Handicapped
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{handicapped}],
        ///  total: total number of Handicapped
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of handicappedId object</returns>
        [HttpGet]
        [Route("get-handicappeds")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetHandicappeds(int ps, int pn,string qs)
        {
            int total = 0;
            List<HandicappedModel> models = _handicappedService.GetHandicappeds(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<HandicappedModel>>()
            {
                Result = models,
                Total = total

            });
        }

        /// <summary>
        /// Get Handicapped by Id 
        /// </summary>
        /// <param name="handicappedId">handicappedId</param>
        /// <returns>Return a single instance of Handicapped</returns>
        [HttpGet]
        [Route("get-handicapped")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetHandicapped(int handicappedId)
        {
            HandicappedModel model = await _handicappedService.GetHandicapped(handicappedId);
            return Ok(new ResponseMessage<HandicappedModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Handicapped
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {handicapped} 
        /// }
        /// </remarks>
        /// <param name="model">Handicapped</param>
        /// <returns>
        /// a single of Handicapped object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-handicapped")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveHandicapped([FromBody] HandicappedModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<HandicappedModel>()
            {
                Result = await _handicappedService.SaveHandicapped(0,model)
            });
        }

        /// <summary>
        /// Update Handicapped
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {handicapped} 
        /// }
        /// </remarks>
        /// <param name="handicappedId">handicappedId</param>
        /// <param name="model">Handicapped</param>
        /// <returns>A newly created Handicapped</returns>
        /// <response code="201">Returns the updated Handicapped</response>
        /// <response code="400">If the Handicapped is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-handicapped/{handicappedId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateHandicapped(int handicappedId,[FromBody]HandicappedModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<HandicappedModel>()
            {
                Result = await _handicappedService.SaveHandicapped(handicappedId,model)
            });
        }

        /// <summary>
        /// Delete a Handicapped
        /// </summary>
        /// <param name="handicappedId">handicappedId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-handicapped/{handicappedId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteHandicapped(int handicappedId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _handicappedService.DeleteHandicapped(handicappedId)
            });
        }
    }
}
