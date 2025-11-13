using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IEthnicGroupService
    {
        List<EthnicGroupModel> GetEthnicGroups(int pageSize, int pageNumber,string searchText, out int total);
        Task<EthnicGroupModel> GetEthnicGroup(int ethnicGroupId);
        Task<EthnicGroupModel> SaveEthnicGroup(int ethnicGroupId, EthnicGroupModel model);
        Task<bool> DeleteEthnicGroup(int ethnicGroupId);
        Task<List<SelectModel>> GetEthnicGroupSelectModels();
    }
}
