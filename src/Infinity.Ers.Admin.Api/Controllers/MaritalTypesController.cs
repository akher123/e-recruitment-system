using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// MaritalType API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.MaritalTypes)]
    [EnableCors("*", "*", "*")]
    public class MaritalTypesController : BaseController
    {
        private readonly IMaritalTypeService _maritalTypeService;
        /// <summary>
        /// MaritalTypesController constructor with IMaritalTypeService
        /// </summary>
        /// <param name="maritalTypeService">Instance of IMaritalTypeService</param>
        public MaritalTypesController(IMaritalTypeService maritalTypeService)
        {
            _maritalTypeService = maritalTypeService;
        }

        /// <summary>
        /// Get all MaritalType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{maritalType}],
        ///  total: total number of MaritalType
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of MaritalType object</returns>
        [HttpGet]
        [Route("get-marital-types")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetMaritalTypes(int ps, int pn, string qs)
        {
            int total = 0;
            List<MaritalTypeModel> maritalTypes = _maritalTypeService.GetMaritalTypes(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<MaritalTypeModel>>()
            {
                Result = maritalTypes,
                Total = total
            });
        }

        /// <summary>
        /// Get MaritalType by Id 
        /// </summary>
        /// <param name="maritalTypeId">maritalTypeId</param>
        /// <returns>Return a single instance of MaritalType</returns>
        [HttpGet]
        [Route("get-marital-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetMaritalType(int maritalTypeId)
        {
            MaritalTypeModel model = await _maritalTypeService.GetMaritalType(maritalTypeId);
            return Ok(new ResponseMessage<MaritalTypeModel>
            {
                Result = model
            });
        }


        /// <summary>
        /// Save MaritalType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {maritalType} 
        /// }
        /// </remarks>
        /// <param name="model">MaritalType</param>
        /// <returns>
        /// a single of MaritalType object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-marital-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveMaritalType([FromBody] MaritalTypeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<MaritalTypeModel>
            {
                Result = await _maritalTypeService.SaveMaritalType(0, model)
            });
        }

        /// <summary>
        /// Update MaritalType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {maritalType} 
        /// }
        /// </remarks>
        /// <param name="maritalTypeId">maritalTypeId</param>
        /// <param name="model">MaritalType</param>
        /// <returns>A newly created MaritalType</returns>
        /// <response code="201">Returns the updated MaritalType</response>
        /// <response code="400">If the MaritalType is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-marital-type/{maritalTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateMaritalType(int maritalTypeId, [FromBody] MaritalTypeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<MaritalTypeModel>
            {
                Result = await _maritalTypeService.SaveMaritalType(maritalTypeId, model)

            });
        }

        /// <summary>
        /// Delete a MaritalType
        /// </summary>
        /// <param name="maritalTypeId">maritalTypeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-marital-type/{maritalTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteMaritalType(int maritalTypeId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _maritalTypeService.DeleteMaritalType(maritalTypeId)
            });
        }

    }
}
