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
    /// Religion API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Religions)]
    [EnableCors("*", "*", "*")]
    public class ReligionsController : BaseController
    {
        private readonly IReligionService _religionService;
        /// <summary>
        /// ReligionsController constructor with IReligionService
        /// </summary>
        /// <param name="religionService">Instance of IReligionService</param>
        public ReligionsController(IReligionService religionService)
        {
            _religionService = religionService;
        }

        /// <summary>
        /// Get all Religion
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{religion}],
        ///  total: total number of Religion
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Religion object</returns>
        [HttpGet]
        [Route("get-religions")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetReligions(int ps, int pn, string qs)
        {
            int total = 0;
            List<ReligionModel> models = _religionService.GetReligions(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ReligionModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Religion by Id 
        /// </summary>
        /// <param name="religionId">religionId</param>
        /// <returns>Return a single instance of Religion</returns>
        [HttpGet]
        [Route("get-religion")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetReligion(int religionId)
        {
            ReligionModel model = await _religionService.GetReligion(religionId);
            return Ok(new ResponseMessage<ReligionModel>()
            {
                Result = model
            });
        }


        /// <summary>
        /// Save Religion
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {religion} 
        /// }
        /// </remarks>
        /// <param name="model">Religion</param>
        /// <returns>
        /// a single of Religion object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-religion")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveReligion([FromBody] ReligionModel model)
        {
            return Ok(new ResponseMessage<ReligionModel>()
            {
                Result = await _religionService.SaveReligion(0, model)
            });
        }

        /// <summary>
        /// Update Religion
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {religion} 
        /// }
        /// </remarks>
        /// <param name="religionId">religionId</param>
        /// <param name="model">Religion</param>
        /// <returns>A newly created Religion</returns>
        /// <response code="201">Returns the updated Religion</response>
        /// <response code="400">If the Religion is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-religion/{religionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateReligion(int religionId, [FromBody] ReligionModel model)
        {
            return Ok(new ResponseMessage<ReligionModel>()
            {
                Result = await _religionService.SaveReligion(religionId, model)
            });
        }

        /// <summary>
        /// Delete a Religion
        /// </summary>
        /// <param name="religionId">religionId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-religion/{religionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteReligion(int religionId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _religionService.DeleteReligion(religionId)
            });
        }
    }
}
