using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IFaqQuestionService
    {
        List<FaqQuestionModel> GetFaqQuestions(int ps, int pn, string qs, out int total);
        Task<FaqQuestionModel> GetFaqQuestion(int faqQuestionId);
        Task<FaqQuestionModel> SaveFaqQuestion(int v, FaqQuestionModel model);
        Task<bool> DeleteFaqQuestion(int faqQuestionId);
        List<SelectModel> GetFaqQuestionSelectModel();
    }
}
