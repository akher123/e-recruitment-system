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

namespace Infinity.Ers.Admin.Api.Controllers
{ /// <summary>
  /// CadreTypesController API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.CadreTypes)]
    public class CadreTypesController : BaseController
    {
        private readonly ICadreTypeService cadreTypeService;
        private readonly IPscCircularTypeService pscCircularTypeService;
        /// <summary>
        /// CadreTypesController constructor with ICadreTypeService
        /// </summary>
        /// <param name="cadreTypeService">Instance of ICadreTypeService</param>
        /// <param name="pscCircularTypeService">Instance of IPscCircularTypeService</param>
        public CadreTypesController(ICadreTypeService cadreTypeService, IPscCircularTypeService pscCircularTypeService)
        {
            this.cadreTypeService = cadreTypeService;
            this.pscCircularTypeService = pscCircularTypeService;
        }

        /// <summary>
        /// Get all CadreType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{cadreType}],
        ///  total: total number of cadreType   
        /// }
        /// </remarks>
        /// <returns>Return list of cadreType object</returns>
        [HttpGet]
        [Route("get-cadre-types")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCadreTypes()
        {
            int total = 0;
            List<CadreTypeModel> models = cadreTypeService.GetCadreTypes();
            return Ok(new ResponseMessage<List<CadreTypeModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get CadreType by Id 
        /// </summary>
        /// <param name="cadreTypeId">cadreTypeId</param>
        /// <returns>Return a single instance of GetCadreType</returns>
        [HttpGet]
        [Route("get-cadre-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCadreType(int cadreTypeId)
        {
            CadreTypeViewModel model = new CadreTypeViewModel();
            model.CadreType = await cadreTypeService.GetCadreType(cadreTypeId);
            model.CircularTypes = await pscCircularTypeService.GetCircularTypesSelectModel();
            return Ok(new ResponseMessage<CadreTypeViewModel>()
            {
                Result = model
            });
        }
        /// <summary>
        /// Save CadreType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {cadreType} 
        /// }
        /// </remarks>
        /// <param name="model">CadreType</param>
        /// <returns>
        /// a single CadreType object
        /// </returns>
        [HttpPost]
        [Route("save-cadre-type")]
        [ModelValidation]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveCadreTypeModel([FromBody] CadreTypeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<CadreTypeModel>()
            {
                Result = await cadreTypeService.SaveCadreType(0, model)
            });
        }
        /// <summary>
        /// Update UpdateCadre
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {updateCadre} 
        /// }
        /// </remarks>
        /// <param name="cadreTypeId">cadreTypeId</param>
        /// <param name="model">CadreType</param>
        /// <returns>A newly created CadreType</returns>
        /// <response code="201">Returns the updated CadreType</response>
        /// <response code="400">If the CadreType is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-cadre-type/{cadreTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateCadreType(int cadreTypeId, [FromBody] CadreTypeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<CadreTypeModel>()
            {
                Result = await cadreTypeService.SaveCadreType(cadreTypeId, model)
            });
        }
        /// <summary>
        /// Delete a CadreType
        /// </summary>
        /// <param name="cadreTypeId">cadreTypeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-cadre-type/{cadreTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteCadreType(int cadreTypeId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await cadreTypeService.DeleteCadreType(cadreTypeId)
            });
        }
    }
}
