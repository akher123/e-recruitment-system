
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public interface IEmployeeService
    {
        Task<EmployeeModel> GetEmploye();
        Task<EmployeeModel> GetEmployeDetail();
        Task<EmployeeModel> SaveEmployee(string employeeId, EmployeeModel model);
        IEnumerable<dynamic> GetReceiverEmployeSelectModel(string user);
        IEnumerable<dynamic> GetSenderEmployeSelectModel(string user);
    }
}
