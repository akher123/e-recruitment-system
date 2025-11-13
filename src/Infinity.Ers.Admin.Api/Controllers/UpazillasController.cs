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
    /// Upazilla API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Upazilla)]
    [EnableCors("*", "*", "*")]
    public class UpazillasController : BaseController
    {
        private readonly IUpazillaService upazillaService;
        private readonly IDivissionService divissionService;
        private readonly IDistrictService districtService;
        /// <summary>
        /// UpazillasController constructor with IUpazillaService
        /// </summary>
        /// <param name="upazillaService">Instance of IUpazillaService</param>
        /// <param name="divissionService">Instance of IDivissionService</param>
        /// <param name="districtService">Instance of IDistrictService</param>
        public UpazillasController(IUpazillaService upazillaService, IDivissionService divissionService, IDistrictService districtService)
        {
            this.upazillaService = upazillaService;
            this.districtService = districtService;
            this.divissionService = divissionService;
        }

        /// <summary>
        /// Get all Upazilla
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{upazilla}],
        ///  total: total number of Upazilla
        /// }
        /// </remarks>
        /// <param name="pageSize">Represents number of page size</param>
        /// <param name="pageNumber">Represents number of page number</param>
        /// <param name="searchText">Represents searching key</param>
        /// <returns>Return list of Upazilla object</returns>
        [HttpGet]
        [Route("get-upazillas")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetUpazillas(int pageSize, int pageNumber, string searchText)
        {
            int total = 0;
            List<UpazillaModel> upazillas = upazillaService.GetUpazillas(pageSize, pageNumber, searchText, out total);
            return Ok(new ResponseMessage<List<UpazillaModel>>()
            {
                Result = upazillas,
                Total = total
            });
        }

        /// <summary>
        /// Get Upazilla by Id 
        /// </summary>
        /// <param name="upazillaId">upazillaId</param>
        /// <returns>Return a single instance of Upazilla</returns>
        [HttpGet]
        [Route("get-upazilla")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetUpazilla(int upazillaId)
        {
            List<SelectModel> divissions = await divissionService.GetDivissionSelectModels();
            UpazillaModel upazila = await upazillaService.GetUpazilla(upazillaId);
            int divissionId = upazillaId > 0 ? upazila.District.DivissionId : 0;
            List<SelectModel> districts = await districtService.GetDistrictSelectModelByDivission(divissionId);
            return Ok(new ResponseMessage<UpazillaViewModel>
            {
                Result = new UpazillaViewModel()
                {
                    Districts = districts,
                    Divissions = divissions,
                    Upazilla = upazila,
                    DivissionId = divissionId
                }
            });
        }

        /// <summary>
        /// Save Upazilla
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {upazilla} 
        /// }
        /// </remarks>
        /// <param name="model">Upazilla</param>
        /// <returns>
        /// a single of Upazilla object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-upazilla")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveUpazilla([FromBody] UpazillaModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<UpazillaModel>
            {
                Result = await upazillaService.SaveUpazilla(0, model)
            });
        }

        /// <summary>
        /// Update Upazilla
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {upazilla} 
        /// }
        /// </remarks>
        /// <param name="upazillaId">upazillaId</param>
        /// <param name="model">Upazilla</param>
        /// <returns>A newly created Upazilla</returns>
        /// <response code="201">Returns the updated Upazilla</response>
        /// <response code="400">If the Upazilla is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-upazilla/{upazillaId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateUpazilla(int upazillaId, [FromBody] UpazillaModel model)
        {
            model.ModifedBy = base.UserId;
            return Ok(new ResponseMessage<UpazillaModel>
            {
                Result = await upazillaService.SaveUpazilla(upazillaId, model)
            });
        }


        /// <summary>
        /// Delete a Upazilla
        /// </summary>
        /// <param name="upazillaId">upazillaId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-upazilla/{upazillaId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteUpazilla(int upazillaId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await upazillaService.DeleteUpazilla(upazillaId)
            });
        }


        /// <summary>
        ///Get Districts by divisionId
        /// </summary>
        /// <param name="divissionId">divissionId</param>
        [HttpGet]
        [Route("get-district-select-models/{divissionId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDistrictSelectModelByDivission(int divissionId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await districtService.GetDistrictSelectModelByDivission(divissionId)
            });
        }


    }
}
