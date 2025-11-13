using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IUpazillaService
    {
        List<UpazillaModel> GetUpazillas(int pageSize, int pageNumber, string searchText, out int total);
        Task<UpazillaModel> GetUpazilla(int upazilaId);
        Task<UpazillaModel> SaveUpazilla(int upazilaId, UpazillaModel model);
        Task<bool> DeleteUpazilla(int upazillaId);
        Task<List<CodeSelectModel>> GetUpazilaSelectModelByDistrict(int districtId);
    }
}
