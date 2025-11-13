using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
namespace Infinity.Ers.ApplicationService
{
   public interface IGradeService
    {
        List<GradeModel> GetGrades(int pageSize, int pageNumber,string searchText, out int total);
        Task<GradeModel> GetGrade(int gradeId);
        Task<GradeModel> SaveGrade(int gradeId, GradeModel model);
        Task<bool> DeleteGrade(int gradeId);
        Task<List<SelectModel>> GetGradeSelectModel();
    }
}
