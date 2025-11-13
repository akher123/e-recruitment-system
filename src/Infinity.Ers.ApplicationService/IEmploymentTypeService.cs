using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IEmploymentTypeService
    {
        List<EmploymentTypeModel> GetEmploymentTypes(int pageSize, int pageNumber,string searchText, out int total);
        Task<EmploymentTypeModel> GetEmploymentType(int employmentTypeId);
        Task<EmploymentTypeModel> SaveEmploymentType(int employmentTypeId, EmploymentTypeModel model);
        Task<bool> DeleteEmploymentType(int employmentTypeId);
        Task<List<SelectModel>> GetEmploymentTypeSelectModels();
       
    }
}
