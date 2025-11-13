using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Infinity.Ers.ApplicationService
{
    public interface IMinistryService
    {
        List<MinistryModel> GetMinistries(int ps, int pn, string qs, out int total);
        Task<MinistryModel> GetMinistry(int ministryId);
        Task<MinistryModel> SaveMinistry(int ministryId, MinistryModel model);
        Task<bool> DeleteMinistry(int ministryId);
        Task<List<SelectModel>> GetMinistrySelectModels(int mTypeid);
    }
}
