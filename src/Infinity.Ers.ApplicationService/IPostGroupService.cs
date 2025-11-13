using System.Collections.Generic;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IPostGroupService
    {
        Task<bool> DeletePostGroup(int postGroupId);
        Task<PostGroupModel> SavePostGroup(int postGroupId, PostGroupModel model);
        Task<PostGroupModel> GetPostGroup(int postGroupId);
        List<PostGroupModel> GetPostGroups(int pageSize, int pageNumber,string searchString, out int total);
        Task <List<SelectModel>> GetPostgroupSelectModels();
    }
}
