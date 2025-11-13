using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IExamTypeService
    {
        List<ExamTypeModel> GetExamTypes(int pageSize, int pageNumber,string searchText, out int total);
        Task<ExamTypeModel> GetExamType(int examTypeId);
        Task<ExamTypeModel> SaveExamType(int examTypeId, ExamTypeModel model);
        Task<bool> DeleteExamType(int examTypeId);
        Task<List<SelectModel>> GetExamTypeSelectModels();
    }
}
