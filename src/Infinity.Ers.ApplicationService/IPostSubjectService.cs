using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IPostSubjectService
    {
        List<PostSubjectModel> GetPostSubjects(int pageSize, int pageNumber,string searchText,int  postId, out int total);
        Task<PostSubjectModel> GetPostSubject(int genderId);
        Task<PostSubjectModel> SavePostSubject(int v, PostSubjectModel model);
        Task<bool> DeletePostSubject(int postSubjectId);
    }
}
