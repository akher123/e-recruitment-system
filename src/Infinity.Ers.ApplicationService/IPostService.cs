using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IPostService
    {
        List<PostModel> GetPosts(int ps, int pn, string q, out int total);
        Task<PostModel> GetPost(int postId);
        Task<PostModel> SavePost(int v, PostModel model);
        Task<bool> DeletePost(int postId);
        PostModel GetPostById(int postId);
        Task<List<SelectModel>> FilterPosts(string searchStr, int circularType);
    }
}
