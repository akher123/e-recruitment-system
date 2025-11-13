using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;

namespace Infinity.Ers.ApplicationService
{
    public interface IExamCategoryService
    {
        List<ExamCategoryModel> GetExamCategories(int pageSize, int pageNumber,string searchText, out int total);
        Task<ExamCategoryModel> GetExamCategory(int examCategoryId);
        Task<ExamCategoryModel> SaveExamCategory(int examCategoryId, ExamCategoryModel model);
        Task<bool> DeleteExamCategory(int examCategoryId);
        List<SelectModel> GetExamCategories();
        Task<List<SelectModel>> GetExamCategorySelectModels();
    }
}
