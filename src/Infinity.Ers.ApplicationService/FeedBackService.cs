using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class FeedBackService : IFeedBackService
    {
        private readonly IErsBaseRepository<FeedBack> _feedBackRepository;
        private readonly IErsBaseRepository<Applicant> _applicantRepository;
        private readonly IActionLogService _actionLogService;
        public FeedBackService(IActionLogService actionLogService, IErsBaseRepository<Applicant> applicantRepository, IErsBaseRepository<FeedBack> feedBackRepository)
        {
            _actionLogService = actionLogService;
            _applicantRepository = applicantRepository;
            _feedBackRepository = feedBackRepository;
        }

        public List<FeedBackModel> GetFeedBacks()
        {
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            IQueryable<FeedBack> queryable = _feedBackRepository.FilterWithInclude(x => x.MsgFromId == userId.ToString() && x.Date >= DateTime.Today);
            List<FeedBack> feedBacks = queryable.OrderByDescending(x=>x.FeedbackId).ToList();
            List<FeedBackModel> models = ObjectConverter<FeedBack, FeedBackModel>.ConvertList(feedBacks).ToList();
            return models;
        }

        public List<FeedBackModel> GetUserFeedBacks()
        {
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            IQueryable<FeedBack> queryable = _feedBackRepository.FilterWithInclude(x => x.Date >= DateTime.Today);
            List<FeedBack> feedBacks = queryable.OrderByDescending(x=>x.FeedbackId).ToList();
            List<FeedBackModel> models = ObjectConverter<FeedBack, FeedBackModel>.ConvertList(feedBacks).ToList();
            return models;
        }

        public List<FeedBackModel> SaveFeedBack(FeedBackModel model)
        {
            if (model == null)
            {
                throw new InfinityNotFoundException("Feedback message not found!");
            }
            FeedBack feedBack = ObjectConverter<FeedBackModel, FeedBack>.Convert(model);
            Guid applicantId = model.MsgFromId.ToGuid();
            Applicant applicant = _applicantRepository.FindOne(x => x.ApplicantId == applicantId);


            feedBack.Message = model.Message;
            feedBack.MsgFromId = model.MsgFromId;
            feedBack.MsgFromName = applicant.ApplicantName;
            feedBack.ContactNumber = applicant.MobileNumber;
            feedBack.MsgToId = model.MsgToId ?? "";
            feedBack.MsgToName = "Admin";
            feedBack.Date = DateTime.Now;
            _feedBackRepository.Save(feedBack);
            _actionLogService.SaveActionLog(feedBack);
            List<FeedBack> feedBacks = _feedBackRepository.FilterWithInclude(x => x.MsgFromId == feedBack.MsgFromId && x.Date>=DateTime.Today).OrderByDescending(x => x.FeedbackId).ToList();
            List<FeedBackModel> models = ObjectConverter<FeedBack, FeedBackModel>.ConvertList(feedBacks).ToList();
            return models;
        }
        
    }
}
