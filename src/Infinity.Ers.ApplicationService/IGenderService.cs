using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.Data;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IGenderService
    {
        List<GenderModel> GetGenders(int pageSize, int pageNumber,string serchText, out int total);
        Task<GenderModel> GetGender(int genderId);
        Task<GenderModel> SaveGender(int genderId, GenderModel model);
        Task<bool> DeleteGender(int genderId);
        Task<List<SelectModel>> GetGenderSelectModels();
    }
}
