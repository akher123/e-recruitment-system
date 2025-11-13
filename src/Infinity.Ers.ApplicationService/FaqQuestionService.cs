using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class FaqQuestionService : IFaqQuestionService
    {
        private readonly IErsBaseRepository<FaqQuestion> _faqQuestionRepository;
        private readonly IActionLogService actionLogService;
        public FaqQuestionService(IActionLogService actionLogService,IErsBaseRepository<FaqQuestion> faqQuestionRepository)
        {
            _faqQuestionRepository = faqQuestionRepository;
            this.actionLogService = actionLogService;
        }

        public List<FaqQuestionModel> GetFaqQuestions(int ps, int pn, string qs, out int total)
        {
            IQueryable<FaqQuestion> faqQuestions = _faqQuestionRepository.FilterWithInclude(x => x.Question.Contains(qs) || String.IsNullOrEmpty(qs));
            total = faqQuestions.Count();
            faqQuestions = faqQuestions.OrderBy(x => x.Question).Skip((pn - 1) * ps).Take(ps);
            List<FaqQuestionModel> models = ObjectConverter<FaqQuestion, FaqQuestionModel>.ConvertList(faqQuestions.ToList()).ToList();
            return models;
        }

        public async Task<FaqQuestionModel> GetFaqQuestion(int faqQuestionId)
        {
            if (faqQuestionId <= 0)
            {
                return new FaqQuestionModel();
            }
            FaqQuestion faqQuestion = await _faqQuestionRepository.FindOneAsync(x => x.FaqQuestionId == faqQuestionId);
            if (faqQuestion == null)
            {
                throw new InfinityNotFoundException("Question not Found!");
            }
            FaqQuestionModel model = ObjectConverter<FaqQuestion, FaqQuestionModel>.Convert(faqQuestion);
            return model;
        }

        public async Task<FaqQuestionModel> SaveFaqQuestion(int faqQuestionId, FaqQuestionModel model)
        {
            bool isExist = await _faqQuestionRepository.ExistsAsync(x => x.Question == model.Question && x.FaqQuestionId != model.FaqQuestionId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Question already exist !");
            }
            FaqQuestion faqQuestion = ObjectConverter<FaqQuestionModel, FaqQuestion>.Convert(model);
            if (faqQuestionId > 0)
            {
                faqQuestion = await _faqQuestionRepository.FindOneAsync(x => x.FaqQuestionId == faqQuestionId);
                if (faqQuestion == null)
                {
                    throw new InfinityNotFoundException("Question not found!");
                }
                faqQuestion.ModifiedBy = model.ModifiedBy;
                faqQuestion.ModifiedDate = DateTime.Now;
            }
            else
            {
                faqQuestion.CreatedBy = model.CreatedBy;
                faqQuestion.CreatedDate = DateTime.Now;
            }
            faqQuestion.Question = model.Question;
            faqQuestion.Remarks = model.Remarks;
            faqQuestion.IsActive = model.IsActive;
            await _faqQuestionRepository.SaveAsync(faqQuestion);
            actionLogService.SaveActionLog(faqQuestion);
            model.FaqQuestionId = faqQuestion.FaqQuestionId;
            return model;
        }

        public async Task<bool> DeleteFaqQuestion(int faqQuestionId)
        {
            if (faqQuestionId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            FaqQuestion faqQuestion = await _faqQuestionRepository.FindOneAsync(x => x.FaqQuestionId == faqQuestionId);
            if (faqQuestion == null)
            {
                throw new InfinityNotFoundException("Question not found");
            }
            else
            {
                return await _faqQuestionRepository.DeleteAsync(faqQuestion);
            }
        }

        public List<SelectModel> GetFaqQuestionSelectModel()
        {
            IQueryable<FaqQuestion> queryable = _faqQuestionRepository.Where(x => x.IsActive);
            List<FaqQuestion> faqQuestions =  queryable.ToList();
            List<SelectModel> questionModels = faqQuestions.Select(x => new SelectModel
            {
                Text = x.Question,
                Value = x.FaqQuestionId
            }).ToList();
            return questionModels;
        }

       
    }
}
