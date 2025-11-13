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
    public class NoticeSubGroupService : INoticeSubGroupService
    {
        private readonly IErsBaseRepository<NoticeSubGroup> noticeSubGroupRepository;
        private readonly IActionLogService actionLogService;
        public NoticeSubGroupService(IActionLogService actionLogService,IErsBaseRepository<NoticeSubGroup> noticeSubGroupRepository)
        {
            this.noticeSubGroupRepository = noticeSubGroupRepository;
            this.actionLogService = actionLogService;
        }

        public List<NoticeSubGroupModel> GetNoticeSubGroups(int ps, int pn, string qs, out int total)
        {
            IQueryable<NoticeSubGroup> queryable = noticeSubGroupRepository.FilterWithInclude(x => x.NoticeSubGroupId>0 && (x.NtcSgTitle.Contains(qs) || String.IsNullOrEmpty(qs)) || (x.NoticeGroup.Title.Contains(qs)),"NoticeGroup").AsQueryable();
            total = queryable.Count();
            queryable = queryable.OrderByDescending(x => x.NoticeSubGroupId).Skip((pn - 1) * ps).Take(ps);
            List<NoticeSubGroupModel> models = ObjectConverter<NoticeSubGroup, NoticeSubGroupModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }

        public async Task<NoticeSubGroupModel> GetNoticeSubGroup(int noticeSubGroupId)
        {
            if (noticeSubGroupId <= 0)
            {
                return new NoticeSubGroupModel();
            }
            NoticeSubGroup noticeSubGroup = await noticeSubGroupRepository.FindOneAsync(x => x.NoticeSubGroupId == noticeSubGroupId);
            if (noticeSubGroup == null)
            {
                throw new InfinityNotFoundException("Notice Detail not Found!");
            }
            NoticeSubGroupModel model = ObjectConverter<NoticeSubGroup, NoticeSubGroupModel>.Convert(noticeSubGroup);
            return model;
        }

        public async Task<NoticeSubGroupModel> SaveNoticeSubGroup(int noticeSubGroupId, NoticeSubGroupModel model)
        {

            NoticeSubGroup noticeSubGroup = ObjectConverter<NoticeSubGroupModel, NoticeSubGroup>.Convert(model);
            if (noticeSubGroupId > 0)
            {
                noticeSubGroup = await noticeSubGroupRepository.FindOneAsync(x => x.NoticeSubGroupId == noticeSubGroupId);
                if (noticeSubGroup == null)
                {
                    throw new InfinityNotFoundException("Notice Detail not found!");
                }
                noticeSubGroup.ModifiedBy = model.ModifiedBy;
                noticeSubGroup.ModifiedDate = DateTime.Now;
            }
            else
            {
                noticeSubGroup.CreatedBy = model.CreatedBy;
                noticeSubGroup.CreatedDate = DateTime.Now;
               
            }
            noticeSubGroup.NtcSgTitle = model.NtcSgTitle;
            noticeSubGroup.OrderId = model.OrderId;
            noticeSubGroup.Remarks = model.Remarks;
            noticeSubGroup.IsActive = model.IsActive;
            await noticeSubGroupRepository.SaveAsync(noticeSubGroup);
            actionLogService.SaveActionLog(noticeSubGroup);
            model.NoticeSubGroupId = noticeSubGroup.NoticeSubGroupId;
            return model;
        }

        public async Task<bool> DeleteNoticeSubGroup(int noticeSubGroupId)
        {
            if (noticeSubGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            NoticeSubGroup noticeSubGroup = await noticeSubGroupRepository.FindOneAsync(x => x.NoticeSubGroupId == noticeSubGroupId);
            if (noticeSubGroup == null)
            {
                throw new InfinityNotFoundException("Notice Detail not found");
            }
            else
            {
                return await noticeSubGroupRepository.DeleteAsync(noticeSubGroup);
            }
        }

      
    }
}
