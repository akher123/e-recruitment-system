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
    /// Divission API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Divissions)]
    [EnableCors("*", "*", "*")]
    public class DivissionsController : BaseController
    {
        private readonly IDivissionService divissionService;
        /// <summary>
        /// DivissionsController constructor with IDivissionService
        /// </summary>
        /// <param name="divissionService">Instance of IDivissionService</param>
        public DivissionsController(IDivissionService divissionService)
        {
            this.divissionService = divissionService;
        }

        /// <summary>
        /// Get all Divissions
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{divission}],
        ///  total: total number of divissions
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-divissions")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetDeivissions(int ps, int pn, string qs)
        {
            int total = 0;
            List<DivissionModel> divissions = divissionService.GetDivissions(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<DivissionModel>>()
            {
                Result = divissions,
                Total = total
            });
        }
        /// <summary>
        /// Get Divission by Id 
        /// </summary>
        /// <param name="divissionId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-divission")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDivission(int divissionId)
        {
            DivissionModel model = await divissionService.GetDivission(divissionId);
            return Ok(new ResponseMessage<DivissionModel>
            {
              Result = model
            });
        }

        /// <summary>
        /// Save Divission
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {divission} 
        /// }
        /// </remarks>
        /// <param name="model">Divission</param>
        /// <returns>
        /// a single Divission object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-divission")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveDivission([FromBody] DivissionModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<DivissionModel>
            {
                Result = await divissionService.SaveDivission(0, model)
            });
        }

        /// <summary>
        /// Update Divission
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {divission} 
        /// }
        /// </remarks>
        /// <param name="divissionId">divissionId</param>
        /// <param name="model">Divission</param>
        /// <returns>A newly created Divission</returns>
        /// <response code="201">Returns the updated Divission</response>
        /// <response code="400">If the Divission is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-divission/{divissionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateDivission(int divissionId, [FromBody] DivissionModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<DivissionModel>
            {
                Result = await divissionService.SaveDivission(divissionId, model)

            });
        }

        /// <summary>
        /// Delete a Divission
        /// </summary>
        /// <param name="divissionId">divissionId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-divission/{divissionId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteDivission(int divissionId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await divissionService.DeleteDivission(divissionId)
            });
        }
    }
}
