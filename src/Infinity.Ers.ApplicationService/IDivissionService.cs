using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IDivissionService
    {
        List<DivissionModel> GetDivissions(int pageSize, int pageNumber,string queryText, out int total);
        Task<DivissionModel> GetDivission(int divissionId);
        Task<DivissionModel> SaveDivission(int divissionId, DivissionModel model);
        Task<bool> DeleteDivission(int divissionId);
        Task<List<SelectModel>> GetDivissionSelectModels();
    }
}
