using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IExamSubjectService
    {
        List<ExamSubjectModel> GetExamSubjects(int ps, int pn, string qs, out int total);
        Task<ExamSubjectModel> GetExamSubject(int examSubjectId);
        Task<ExamSubjectModel> SaveExamSubject(int v, ExamSubjectModel model);
        Task<bool> DeleteExamSubject(int examSubjectId);
    }
}
