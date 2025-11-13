using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IDepartmentService
    {
        List<DepartmentModel> GetDepartments(int pageSize, int pageNumber,string searchText, out int total);
        Task<DepartmentModel> GetDepartment(int id);
        Task<DepartmentModel> SaveDepartment(int v, DepartmentModel model);
        Task<bool> DeleteDepartment(int departmentId);
        Task<List<SelectModel>> GetDepartmentSelectModels();
    }
}
