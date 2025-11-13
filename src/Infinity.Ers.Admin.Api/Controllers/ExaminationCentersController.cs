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
    /// ExaminationCenter API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.ExaminationCenters)]
    [EnableCors("*", "*", "*")]
    public class ExaminationCentersController : BaseController
    {
        private readonly IExaminationCenterService _examinationCenterService;
        /// <summary>
        /// ExaminationCentersController constructor with IExaminationCenterService
        /// </summary>
        /// <param name="examinationCenterService">Instance of IExaminationCenterService</param>
        public ExaminationCentersController(IExaminationCenterService examinationCenterService)
        {
            this._examinationCenterService = examinationCenterService;
        }

        /// <summary>
        /// Get all ExaminationCenters
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{examinationCenter}],
        ///  total: total number of ExaminationCenters
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-examination-centers")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetExaminationCenters(int ps, int pn, string qs)
        {
            int total = 0;
            List<ExaminationCenterModel> examinationCenterModel = _examinationCenterService.GetExaminationCenters(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<ExaminationCenterModel>>()
            {
                Result = examinationCenterModel,
                Total = total
            });
        }
        /// <summary>
        /// Get ExaminationCenter by Id 
        /// </summary>
        /// <param name="examinationCenterId"></param>
        /// <returns>A single instance of ExaminationCenter</returns>
        [HttpGet]
        [Route("get-examination-center")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExaminationCenter(int examinationCenterId)
        {
            ExaminationCenterModel model = await _examinationCenterService.GetExaminationCenter(examinationCenterId);
            return Ok(new ResponseMessage<ExaminationCenterModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save ExaminationCenter
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examinationCenter} 
        /// }
        /// </remarks>
        /// <param name="model">ExaminationCenter</param>
        /// <returns>
        /// a single ExaminationCenter object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-examination-center")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExaminationCenter([FromBody] ExaminationCenterModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExaminationCenterModel>
            {
                Result = await _examinationCenterService.SaveExaminationCenter(0, model)
            });
        }
        /// <summary>
        /// Update ExaminationCenter
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examinationCenter} 
        /// }
        /// </remarks>
        /// <param name="examinationCenterId">examinationCenterId</param>
        /// <param name="model">ExaminationCenter</param>
        /// <returns>A newly created ExaminationCenter</returns>
        /// <response code="201">Returns the updated ExaminationCenter</response>
        /// <response code="400">If the ExaminationCenter is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-examination-center/{examinationCenterId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExaminationCenter(int examinationCenterId, [FromBody]ExaminationCenterModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExaminationCenterModel>
            {
                Result = await _examinationCenterService.SaveExaminationCenter(examinationCenterId, model)
            });
        }
        /// <summary>
        /// Delete a ExaminationCenter
        /// </summary>
        /// <param name="id">examinationCenterId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-examination-center/{id}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteExaminationCenter(int id)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _examinationCenterService.DeleteExaminationCenter(id)
            });
        }

    }
}
