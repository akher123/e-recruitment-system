using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public interface IFaqAnswerService
    {
        List<FaqAnswerModel> GetFaqAnswers(int ps, int pn, string qs, out int total);
        Task<FaqAnswerModel> GetFaqAnswer(int faqQuestionId);
        Task<FaqAnswerModel> SaveFaqAnswer(int v, FaqAnswerModel model);
        Task<bool> DeleteFaqAnswer(int faqAnswerId);
        List<FaqAnswerModel> GetFaqAnswersByQuestion(int faqQuestionId);
    }
}
