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
{   /// <summary>
    /// Department API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Departments)]
    [EnableCors("*", "*", "*")]
    public class DepartmentsController:BaseController
    {
        private readonly IDepartmentService departmentService;
        /// <summary>
        /// DepartmentsController constructor with IDepartmentService
        /// </summary>
        /// <param name="departmentService">Instance of IDepartmentService</param>
        public DepartmentsController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }
        /// <summary>
        /// Get all Department
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{department}],
        ///  total: total number of Department
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Department object</returns>
        [HttpGet]
        [Route("get-departments")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetDepartments(int ps, int pn,string qs)
        {
            int total = 0;
            List<DepartmentModel> departments = departmentService.GetDepartments(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<DepartmentModel>>()
            {
                Result = departments,
                Total = total
            });
        }
        /// <summary>
        /// Get Department by Id 
        /// </summary>
        /// <param name="departmentId">departmentId</param>
        /// <returns>Return a single instance of Department</returns>
        [HttpGet]
        [Route("get-department")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDepartment(int departmentId)
        {
            DepartmentModel model = await departmentService.GetDepartment(departmentId);
            return Ok(new ResponseMessage<DepartmentModel>
            {
                Result = model
            });
        }
        /// <summary>
        /// Save Department
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {department} 
        /// }
        /// </remarks>
        /// <param name="model">Department</param>
        /// <returns>
        /// a single Department object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-department")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveDepartment([FromBody] DepartmentModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<DepartmentModel>
            {
                Result = await departmentService.SaveDepartment(0, model)
            });
        }
        /// <summary>
        /// Update Department
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {department} 
        /// }
        /// </remarks>
        /// <param name="departmentId">departmentId</param>
        /// <param name="model">Department</param>
        /// <returns>A newly created Department</returns>
        /// <response code="201">Returns the updated Department</response>
        /// <response code="400">If the Department is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-department/{departmentId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateDepartment(int departmentId, [FromBody] DepartmentModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<DepartmentModel>
            {
                Result = await departmentService.SaveDepartment(departmentId, model)

            });
        }
        /// <summary>
        /// Delete a Department
        /// </summary>
        /// <param name="departmentId">departmentId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-department/{departmentId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteDepartment(int departmentId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await departmentService.DeleteDepartment(departmentId)
            });
        }
    }
}
