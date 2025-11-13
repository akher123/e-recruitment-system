
using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Employee API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Employees)]
    [EnableCors("*", "*", "*")]
    public class EmployeesController : BaseController
    {
        private readonly IEmployeeService _employeeService;

        private readonly IGenderService _genderService;
        private readonly IDepartmentService _departmentService;
        private readonly IDesignationService _designationService;
        private readonly IReligionService _religionService;
        /// <summary>
        /// EmployeesController constructor with IEmployeeService
        /// </summary>
        /// <param name="employeeService">Instance of IEmployeeService</param>
        /// <param name="genderService">Instance of IGenderService</param>
        /// <param name="departmentService">Instance of IDepartmentService</param>
        /// /// <param name="designationService">Instance of IDesignationService</param>
        /// <param name="religionService">Instance of IReligionService</param>

        public EmployeesController(IEmployeeService employeeService,
            IGenderService genderService,
            IDepartmentService departmentService,
            IDesignationService designationService,
            IReligionService religionService)
        {
            this._employeeService = employeeService;
            this._genderService = genderService;
            this._departmentService = departmentService;
            this._designationService = designationService;
            this._religionService = religionService;
        }
        /// <summary>
        /// Get all Eemployees
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{employee}],
        ///  total: total number of employees
        /// }
        /// </remarks>
        /// <returns>List of Employees</returns>
        [HttpGet]
        [Route("get-employee-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetEmployeeDetail()
        {
            EmployeeModel employee = await _employeeService.GetEmployeDetail();
            employee.Age = employee.DateOfBirth.ToPeriod(DateTime.Now);

            return Ok(new ResponseMessage<EmployeeModel>()
            {
                Result = employee,
            });
        }
        /// <summary>
        /// Get Employee by Id 
        /// </summary>
        /// <returns>A single instance of  Employee object</returns>
        [HttpGet]
        [Route("get-employee")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetEmployee()
        {
            EmployeeViewModel vm = new EmployeeViewModel();
            vm.Employee = await _employeeService.GetEmploye();
            vm.Genders = await _genderService.GetGenderSelectModels();
            vm.Departments = await _departmentService.GetDepartmentSelectModels();
            vm.Designations = await _designationService.GetDesignationsSelectModel();
            vm.Religions = await _religionService.GetReligionSelectModels();
            return Ok(new ResponseMessage<EmployeeViewModel>
            {
                Result = vm
            });
        }

        /// <summary>
        /// Save Employee
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {employee} 
        /// }
        /// </remarks>
        /// <param name="model">Employee</param>
        /// <returns>
        /// A single Employee object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-employee")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveEmployee([FromBody] EmployeeModel model)
        {
            return Ok(new ResponseMessage<EmployeeModel>
            {
                Result = await _employeeService.SaveEmployee("", model)
            });
        }



    }
}
