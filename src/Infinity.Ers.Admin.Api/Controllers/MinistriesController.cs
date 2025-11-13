

using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Ministry API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Ministries)]
    [EnableCors("*", "*", "*")]
    public class MinistriesController : BaseController
    {
        private readonly IMinistryService ministryService;
        /// <summary>
        /// MinistriesController constructor with IMinistryService
        /// </summary>
        /// <param name="ministryService">Instance of IMinistryService</param>
        public MinistriesController(IMinistryService ministryService)
        {
            this.ministryService = ministryService;
        }

        /// <summary>
        /// Get all Ministry
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{ministry}],
        ///  total: total number of Ministry
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Ministry object</returns>
        [HttpGet]
        [Route("get-ministries")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetMinistries(int ps, int pn, string qs)
        {
            int total = 0;
            List<MinistryModel> ministries = ministryService.GetMinistries(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<MinistryModel>>()
            {
                Result = ministries,
                Total = total
            });
        }

        /// <summary>
        /// Get Ministry by Id 
        /// </summary>
        /// <param name="ministryId">ministryId</param>
        /// <returns>Return a single instance of Ministry</returns>
        [HttpGet]
        [Route("get-ministry")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetMinistry(int ministryId)
        {
            MinistryModel model = await ministryService.GetMinistry(ministryId);
            return Ok(new ResponseMessage<MinistryModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Ministry
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {ministry} 
        /// }
        /// </remarks>
        /// <param name="model">Ministry</param>
        /// <returns>
        /// a single of Ministry object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-ministry")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveMinistry([FromBody] MinistryModel model)
        {
            return Ok(new ResponseMessage<MinistryModel>
            {
                Result = await ministryService.SaveMinistry(0, model)
            });
        }

        /// <summary>
        /// Update Ministry
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {ministry} 
        /// }
        /// </remarks>
        /// <param name="ministryId">ministryId</param>
        /// <param name="model">Ministry</param>
        /// <returns>A newly created Ministry</returns>
        /// <response code="201">Returns the updated Ministry</response>
        /// <response code="400">If the Ministry is null</response> 
        [HttpPut]
        [Route("update-ministry/{ministryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateMinistry(int ministryId, [FromBody] MinistryModel model)
        {
            return Ok(new ResponseMessage<MinistryModel>
            {
                Result = await ministryService.SaveMinistry(ministryId, model)

            });
        }

        /// <summary>
        /// Delete a Ministry
        /// </summary>
        /// <param name="ministryId">ministryId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-ministry/{ministryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteMinistry(int ministryId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await ministryService.DeleteMinistry(ministryId)
            });
        }
    }
}
