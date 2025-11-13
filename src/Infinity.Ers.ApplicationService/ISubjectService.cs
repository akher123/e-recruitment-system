using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ISubjectService
    {
        List<SubjectModel> GetSubjects(int pageSize, int pageNumber, string searchText, out int total);
        Task<SubjectModel> GetSubject(int subjectId);
        Task<SubjectModel> SaveSubject(int subjectId, SubjectModel model);
        Task<bool> DeleteSubject(int subjectId);
        Task<List<SelectModel>> FilterSubjects(string searchStr);
        Task<List<SelectModel>> GetSubjectsSelectModelByExamination(int examinationId);
    }
}
