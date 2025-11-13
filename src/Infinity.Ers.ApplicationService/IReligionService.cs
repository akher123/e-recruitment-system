using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IReligionService
    {
        List<ReligionModel> GetReligions(int ps, int pn, string qs, out int total);
        Task<ReligionModel> GetReligion(int religionId);
        Task<ReligionModel> SaveReligion(int religionId, ReligionModel model);
        Task<bool> DeleteReligion(int religionId);
        Task<List<SelectModel>> GetReligionSelectModels();
    }
}
