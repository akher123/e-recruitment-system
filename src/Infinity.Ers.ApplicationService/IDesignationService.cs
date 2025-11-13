using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public interface IDesignationService
    {
        List<DesignationModel> GetDesignations(int pageSize, int pageNumber, string searchText, out int total);
        Task<DesignationModel> GetDesignation(int designationId);
        Task<DesignationModel> SaveDesignation(int designationId, DesignationModel model);
        Task<bool> DeleteDesignation(int designationId);
        Task<List<SelectModel>> GetDesignationsSelectModel();
    }
}
