using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IEmploymentService
    {
        List<EmploymentModel> GetEmployments();
        Task<EmploymentModel> GetEmployment(int employmentId);
        Task<EmploymentModel> SaveEmployment(int employmentId, EmploymentModel model);
        Task<bool> DeleteEmployment(int employmentId);
        string GetExperiance();
    }
}
