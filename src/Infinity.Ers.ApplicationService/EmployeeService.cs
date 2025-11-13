
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IErsBaseRepository<Employee> _employeeRepository;
        private readonly IApprovalDetailService approvalDetailService;
        private readonly IActionLogService actionLogService;
        public EmployeeService(IActionLogService actionLogService, IApprovalDetailService approvalDetailService, IErsBaseRepository<Employee> employeeRepository)
        {
            _employeeRepository = employeeRepository;
            this.approvalDetailService = approvalDetailService;
            this.actionLogService = actionLogService;
        }

      
        public async Task<EmployeeModel> GetEmploye()
        {
            List<SelectModel> list = approvalDetailService.GetselectProcessModel();

            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.Admin || x == Roles.SuperAdmin))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                //Employee employee = await _employeeRepository.FindOneAsync(x => x.EmployeeId == userId, new List<string> { "Gender", "Department", "Designation", "Religion" });
                Employee employee = await _employeeRepository.FindOneAsync(x => x.EmployeeId == userId);
                if (employee == null)
                {
                    return new EmployeeModel()
                    {
                        DateOfBirth = DateTime.Now.AddYears(-18),
                        JoiningDate = DateTime.Now,
                        EmployeeRefId = GetNewEmployeeRefId()
                    };
                }
                return ObjectConverter<Employee, EmployeeModel>.Convert(employee);
            }
        }


        public async Task<EmployeeModel> SaveEmployee(string employeeId, EmployeeModel model)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.Admin || x == Roles.SuperAdmin))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            else
            {
                string logInUserId = ConfigurationResolver.Get().LoggedInUser.UserId;
                if (model == null)
                {
                    throw new InfinityArgumentMissingException("Employee data missing");
                }
                Employee employee = ObjectConverter<EmployeeModel, Employee>.Convert(model);
                Guid empId = logInUserId.ToGuid();
                employee = await _employeeRepository.FindOneAsync(x => x.EmployeeId == empId);
                if (employee != null)
                {
                    employee.ModifiedBy = logInUserId;
                    employee.ModifiedDate = DateTime.Now;
                }
                else
                {
                    employee = ObjectConverter<EmployeeModel, Employee>.Convert(model);
                    employee.EmployeeId = empId;
                    employee.EmployeeRefId = GetNewEmployeeRefId();
                    employee.CreatedBy = logInUserId;
                    employee.CreatedDate = DateTime.Now;
                    employee.IsActive = true;
                }
                employee.CardId = model.OfficeCardNo;
                employee.Name = model.Name;
                employee.Phone = model.Phone;
                employee.Email = model.Email;
                employee.FamilyContact = model.FamilyContact;
                employee.OfficePhone = model.OfficePhone;
                employee.FatherName = model.FatherName;
                employee.MotherName = model.MotherName;
                employee.PresentAddress = model.PresentAddress;
                employee.PermanentAddress = model.PermanentAddress;
                employee.JoiningDate = model.JoiningDate;
                employee.NID = model.NID;
                employee.ReligionId = model.ReligionId;
                employee.DateOfBirth = model.DateOfBirth;
                employee.OfficeCardNo = model.OfficeCardNo;
                employee.ImageUrl = model.ImageUrl;
                employee.SignatureUrl = model.SignatureUrl;

                employee.GenderId = model.GenderId;
                employee.DepartmentId = model.DepartmentId;
                employee.ReligionId = model.ReligionId;
                employee.DesignationId = model.DesignationId;
                employee.IsApporved = true;
                await _employeeRepository.SaveAsync(employee);
                actionLogService.SaveActionLog(employee);
                model.EmployeeId = employee.EmployeeId;
                return model;
            }

        }


        private string GetNewEmployeeRefId()
        {
            string maxRefId = _employeeRepository.AsQueryable().ToList().Max(x => x.EmployeeRefId.Substring(2, 6));
            maxRefId = maxRefId.PadingWith(6, "ID");
            return maxRefId;
        }

        public async Task<EmployeeModel> GetEmployeDetail()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.Admin || x == Roles.SuperAdmin))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                Employee employee = await _employeeRepository.FindOneAsync(x => x.EmployeeId == userId, new List<string> { "Gender", "Religion", "Department", "Designation" });
                if (employee == null)
                {
                    return new EmployeeModel() { DateOfBirth = DateTime.Now.AddYears(-18) };
                }
                return ObjectConverter<Employee, EmployeeModel>.Convert(employee);

            }
        }

        public IEnumerable<dynamic> GetReceiverEmployeSelectModel(string user)
        {

            List<SelectModel> selectModels = new List<SelectModel>();
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.Admin || x == Roles.SuperAdmin))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            else
            {
                if (user.Equals("00000000-0000-0000-0000-000000000000"))
                {
                    user = "166d4874-7b36-43d8-8be3-dcd738763141";
                } 
                //Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                //string loggedInUserRole = ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault();
                DataTable dataTable = _employeeRepository.ExecWithSqlQuery(String.Format("exec spGetEmployeeSelectModels '{0}'", user));
                return dataTable.ToJson().ToList();
            }
        }



        public IEnumerable<dynamic> GetSenderEmployeSelectModel(string user)
        {
            List<SelectModel> selectModels = new List<SelectModel>();
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.Admin || x == Roles.SuperAdmin))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            else
            {
                //Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                //string loggedInUserRole = ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault();
                DataTable dataTable = _employeeRepository.ExecWithSqlQuery(String.Format("exec spGetEmployeeSelectModels '{0}'", user));
                return dataTable.ToJson().ToList();
            }
        }
    }
}
