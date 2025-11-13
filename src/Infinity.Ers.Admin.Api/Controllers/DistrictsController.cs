using Infinity.Ers.Admin.Api.Models;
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
    /// District API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Districts)]
    [EnableCors("*", "*", "*")]
    public class DistrictsController : BaseController
    {
        private readonly IDistrictService _districtService;
        private readonly IDivissionService _divissionService;
        /// <summary>
        /// DistrictsController constructor with IDistrictService,IDivissionService
        /// </summary>
        /// <param name="districtService">Instance of IDistrictService</param>
        /// <param name="divissionService">Instance of IDivissionService</param>
        public DistrictsController(IDistrictService districtService, IDivissionService divissionService)
        {
            this._districtService = districtService;
            this._divissionService = divissionService;
        }

        /// <summary>
        /// Get all Districts
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{district}],
        ///  total: total number of district
        /// }
        /// </remarks>
        /// <param name="pageSize">Represents number of page size</param>
        /// <param name="pageNumber">Represents number of page number</param>
        /// <param name="searchText">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-districts")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetDistricts(int pageSize, int pageNumber, string searchText)
        {
            int total = 0;
            List<DistrictModel> districts = _districtService.GetDistricts(pageSize, pageNumber, searchText, out total);
            return Ok(new ResponseMessage<List<DistrictModel>>()
            {
                Result = districts,
                Total = total
            });
        }
        /// <summary>
        /// Get District by Id 
        /// </summary>
        /// <param name="districtId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-district")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDistrict(int districtId)
        {
            DistrictModel model = await _districtService.GetDistrict(districtId);
            List<SelectModel> divissions = await _divissionService.GetDivissionSelectModels();
            return Ok(new ResponseMessage<DistrictViewModel>
            {
                Result = new DistrictViewModel() { District = model, Divissions = divissions }
            });
        }
        /// <summary>
        /// Save District
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {district} 
        /// }
        /// </remarks>
        /// <param name="model">District</param>
        /// <returns>
        /// a single District object
        /// </returns>

        [HttpPost]
        [ModelValidation]
        [Route("save-district")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveDistrict([FromBody] DistrictModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<DistrictModel>
            {
                Result = await _districtService.SaveDistrict(0, model)
            });
        }

        /// <summary>
        /// Update District
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {district} 
        /// }
        /// </remarks>
        /// <param name="districtId">districtId</param>
        /// <param name="model">District</param>
        /// <returns>A newly created District</returns>
        /// <response code="201">Returns the updated District</response>
        /// <response code="400">If the District is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-district/{districtId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateDistrict(int districtId, [FromBody] DistrictModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<DistrictModel>
            {
                Result = await _districtService.SaveDistrict(districtId, model)

            });
        }

        /// <summary>
        /// Delete a District
        /// </summary>
        /// <param name="districtId">districtId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-district/{districtId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteDistrict(int districtId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _districtService.DeleteDistrict(districtId)
            });
        }


    }
}
