using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IPostSubGroupService
    {
        List<PostSubGroupModel> GetPostSubGroups(int pageSize, int pageNumber, string searchText, out int total);
        Task<PostSubGroupModel> GetPostSubGroup(int postSubGroupId);
        Task<PostSubGroupModel> SavePostSubGroup(int postSubGroupId, PostSubGroupModel model);
        Task<bool> DeletePostSubGroup(int postSubGroupId);
        Task<List<SelectModel>> GetPostSubGroupSelectModels(int psotGroupId);
    }
}
