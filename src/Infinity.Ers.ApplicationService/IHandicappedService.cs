using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IHandicappedService
    {
        List<HandicappedModel> GetHandicappeds(int pageSize, int pageNumber,string searchText, out int total);
        Task<HandicappedModel> GetHandicapped(int handicappedId);
        Task<HandicappedModel> SaveHandicapped(int handicappedId, HandicappedModel model);
        Task<bool> DeleteHandicapped(int handicappedId);
        Task<List<SelectModel>> GetHandicappedSelectModels();
    }
}
