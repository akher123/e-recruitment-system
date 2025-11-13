using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class FaqAnswerService : IFaqAnswerService
    {
        private readonly IErsBaseRepository<FaqAnswer> _faqAnswerRepository;
        private readonly IActionLogService actionLogService;
        public FaqAnswerService(IActionLogService actionLogService,IErsBaseRepository<FaqAnswer> faqAnswerRepository)
        {
            _faqAnswerRepository = faqAnswerRepository;
            this.actionLogService = actionLogService;
        }



        public List<FaqAnswerModel> GetFaqAnswers(int ps, int pn, string qs, out int total)
        {
            IQueryable<FaqAnswer> faqAnswers = _faqAnswerRepository.FilterWithInclude(x => x.Answer.Contains(qs) || String.IsNullOrEmpty(qs), "FaqQuestion");
            total = faqAnswers.Count();
            faqAnswers = faqAnswers.OrderBy(x => x.Answer).Skip((pn - 1) * ps).Take(ps);
            List<FaqAnswerModel> models = ObjectConverter<FaqAnswer, FaqAnswerModel>.ConvertList(faqAnswers.ToList()).ToList();
            return models;
        }

        public async Task<FaqAnswerModel> GetFaqAnswer(int faqAnswerId)
        {
            if (faqAnswerId <= 0)
            {
                return new FaqAnswerModel();
            }
            FaqAnswer faqAnswer = await _faqAnswerRepository.FindOneAsync(x => x.FaqAnswerId == faqAnswerId);
            if (faqAnswer == null)
            {
                throw new InfinityNotFoundException("Question not Found!");
            }
            FaqAnswerModel model = ObjectConverter<FaqAnswer, FaqAnswerModel>.Convert(faqAnswer);
            return model;
        }

        public async Task<FaqAnswerModel> SaveFaqAnswer(int faqAnswerId, FaqAnswerModel model)
        {
            bool isExist = await _faqAnswerRepository.ExistsAsync(x => x.Answer == model.Answer && x.FaqAnswerId != model.FaqAnswerId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Answer already exist !");
            }
            FaqAnswer faqAnswer = ObjectConverter<FaqAnswerModel, FaqAnswer>.Convert(model);
            if (faqAnswerId > 0)
            {
                faqAnswer = await _faqAnswerRepository.FindOneAsync(x => x.FaqAnswerId == faqAnswerId);
                if (faqAnswer == null)
                {
                    throw new InfinityNotFoundException("Answer not found!");
                }
                faqAnswer.ModifiedBy = model.ModifiedBy;
                faqAnswer.ModifiedDate = DateTime.Now;

            }
            else
            {
                faqAnswer.IsActive = true;
                faqAnswer.CreatedBy = model.CreatedBy;
                faqAnswer.CreatedDate = DateTime.Now;
            }
            faqAnswer.FaqQuastionId = model.FaqQuastionId;
            faqAnswer.Answer = model.Answer;
            faqAnswer.Remarks = model.Remarks;
            faqAnswer.IsActive = model.IsActive;
            await _faqAnswerRepository.SaveAsync(faqAnswer);
            actionLogService.SaveActionLog(faqAnswer);
            model.FaqAnswerId = faqAnswer.FaqAnswerId;
            return model;
        }

        public async Task<bool> DeleteFaqAnswer(int faqAnswerId)
        {
            if (faqAnswerId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            FaqAnswer faqAnswer = await _faqAnswerRepository.FindOneAsync(x => x.FaqAnswerId == faqAnswerId);
            if (faqAnswer == null)
            {
                throw new InfinityNotFoundException("Answer not found");
            }
            else
            {
                return await _faqAnswerRepository.DeleteAsync(faqAnswer);
            }
        }

        public List<FaqAnswerModel> GetFaqAnswersByQuestion(int faqQuestionId)
        {
            List<FaqAnswer> faqAnswers = _faqAnswerRepository.FilterWithInclude(x => x.FaqQuastionId == faqQuestionId, "FaqQuestion").ToList();
            List<FaqAnswerModel> models = ObjectConverter<FaqAnswer, FaqAnswerModel>.ConvertList(faqAnswers).ToList();
            return models;
        }
    }
}
