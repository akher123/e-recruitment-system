using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IDistrictService
    {
        List<DistrictModel> GetDistricts(int pageSize, int pageNumber,string searchText, out int total);
        Task<DistrictModel> GetDistrict(int districtId);
        Task<DistrictModel> SaveDistrict(int v, DistrictModel model);
        Task<bool> DeleteDistrict(int districtId);
        Task<List<SelectModel>> GetDistrictSelectModelByDivission(int divissionId);
        Task<List<SelectModel>> GetDistrictSelectModel();
    }
}
