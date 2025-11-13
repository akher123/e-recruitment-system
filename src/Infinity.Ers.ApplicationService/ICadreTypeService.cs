using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ICadreTypeService
    {
        List<CadreTypeModel> GetCadreTypes();
        Task<CadreTypeModel> GetCadreType(int cadreTypeId);
        Task<CadreTypeModel> SaveCadreType(int cadreTypeId, CadreTypeModel model);
        Task<bool> DeleteCadreType(int cadreTypeId);
        Task<List<SelectModel>> GetCadreTypesSelectModel();
        Task<List<SelectModel>> GetCadreListSelectModel();
    }
}
