using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public interface IMaritalTypeService
    {
        List<MaritalTypeModel> GetMaritalTypes(int pageSize, int pageNumber, string searchText, out int total);
        Task<MaritalTypeModel> GetMaritalType(int maritalTypeId);
        Task<MaritalTypeModel> SaveMaritalType(int maritalTypeId, MaritalTypeModel model);
        Task<bool> DeleteMaritalType(int maritalTypeId);
        Task<List<CodeSelectModel>> GetMaritalTypeSelectModels();
    }
}
