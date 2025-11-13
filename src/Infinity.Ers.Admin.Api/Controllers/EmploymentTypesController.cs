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
    /// EmploymentType API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.EmploymentTypes)]
    [EnableCors("*", "*", "*")]
    public class EmploymentTypesController : BaseController
    {
        private readonly IEmploymentTypeService _employmentTypeService;
        /// <summary>
        /// EmploymentTypesController constructor with IEmploymentTypeService
        /// </summary>
        /// <param name="employmentTypeService">Instance of IEmploymentTypeService</param>
        public EmploymentTypesController(IEmploymentTypeService employmentTypeService)
        {
            _employmentTypeService = employmentTypeService;
        }

        /// <summary>
        /// Get all EmploymentType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{employmentType}],
        ///  total: total number of EmploymentType
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>List of EmploymentType</returns>
        [HttpGet]
        [Route("get-employment-types")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetEmploymentTypes(int ps, int pn, string qs)
        {
            int total = 0;
            List<EmploymentTypeModel> models = _employmentTypeService.GetEmploymentTypes(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<EmploymentTypeModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get EmploymentType by Id 
        /// </summary>
        /// <param name="employmentTypeId"></param>
        /// <returns>a single EmploymentType object</returns>
        [HttpGet]
        [Route("get-employment-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetEmploymentType(int employmentTypeId)
        {
            EmploymentTypeModel model = await _employmentTypeService.GetEmploymentType(employmentTypeId);
            return Ok(new ResponseMessage<EmploymentTypeModel>()
            {
                Result = model
            });
        }
        /// <summary>
        /// Save EmploymentType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {employmentType} 
        /// }
        /// </remarks>
        /// <param name="model">BloodGroup</param>
        /// <returns>
        /// a single EmploymentType object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-employment-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveEmploymentType([FromBody]EmploymentTypeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<EmploymentTypeModel>()
            {
                Result = await _employmentTypeService.SaveEmploymentType(0, model)
            });
        }

        /// <summary>
        /// Update EmploymentType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {blood group} 
        /// }
        /// </remarks>
        /// <param name="employmentTypeId">employmentTypeId</param>
        /// <param name="model">EmploymentType</param>
        /// <returns>A newly created EmploymentType</returns>
        /// <response code="201">Returns the updated EmploymentType</response>
        /// <response code="400">If the EmploymentType is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-employment-type/{employmentTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateEmploymentType(int employmentTypeId, [FromBody]EmploymentTypeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<EmploymentTypeModel>()
            {
                Result = await _employmentTypeService.SaveEmploymentType(employmentTypeId, model)
            });
        }

        /// <summary>
        /// Delete a EmploymentType
        /// </summary>
        /// <param name="employmentTypeId">employmentTypeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-employment-type/{employmentTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteEmploymentType(int employmentTypeId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _employmentTypeService.DeleteEmploymentType(employmentTypeId)
            });
        }
    }


}
