using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IFreedomFighterService
    {
        List<FreedomFighterModel> GetFreedomFighters(int pageSize, int pageNumber,string searchText, out int total);
        Task<FreedomFighterModel> GetFreedomFighter(int freedomFighterId);
        Task<FreedomFighterModel> SaveFreedomFighter(int freedomFighterId, FreedomFighterModel model);
        Task<bool> DeleteFreedomFighter(int freedomFighterId);
        Task<List<SelectModel>> GetFreedomFighterSelectModels();
    }
}
