using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;

namespace Infinity.Ers.ApplicationService
{
    public class NoticeGroupService : INoticeGroupService
    {
        private readonly ErsBaseRepository<NoticeGroup> noticeGroupRepository;
        private readonly ErsBaseRepository<NoticeDetail> noticeDetailRepository;
        private readonly IActionLogService actionLogService;
        public NoticeGroupService(IActionLogService actionLogService,ErsBaseRepository<NoticeDetail> noticeDetailRepository,ErsBaseRepository<NoticeGroup> noticeGroupRepository)
        {
            this.noticeGroupRepository = noticeGroupRepository;
            this.noticeDetailRepository = noticeDetailRepository;
            this.actionLogService = actionLogService;
        }

        public List<NoticeGroupModel> GetNoticeGroups(int ps, int pn, string qs, out int total)
        {
            IQueryable<NoticeGroup> queryable = noticeGroupRepository.FilterWithInclude(x => x.NoticeGroupId>0 && ((x.Title.Contains(qs) || String.IsNullOrEmpty(qs)))).AsQueryable();
            total = queryable.Count();
            queryable = queryable.OrderByDescending(x => x.NoticeGroupId).Skip((pn - 1) * ps).Take(ps);
            List<NoticeGroupModel> models = ObjectConverter<NoticeGroup, NoticeGroupModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }
        public async Task<NoticeGroupModel> GetNoticeGroup(int noticeGroupId)
        {
            if (noticeGroupId <= 0)
            {
                return new NoticeGroupModel();
            }
            NoticeGroup noticeGroup = await noticeGroupRepository.FindOneAsync(x => x.NoticeGroupId == noticeGroupId);
            if (noticeGroup == null)
            {
                throw new InfinityNotFoundException("Notice not Found!");
            }
            NoticeGroupModel model = ObjectConverter<NoticeGroup, NoticeGroupModel>.Convert(noticeGroup);
            return model;
        }

        public List<NoticeGroupModel> GetNoticeGroups()
        {
            List<NoticeGroup> groupLis = noticeGroupRepository.GetAllInclude("NoticeSubGroups").Where(x => x.IsActive).ToList();
            List<NoticeGroupModel> models = ObjectConverter<NoticeGroup, NoticeGroupModel>.ConvertList(groupLis.ToList()).ToList();
            return models;
        }
        
        public async Task<NoticeGroupModel> SaveNoticeGroup(int noticeGroupId, NoticeGroupModel model)
        {
            bool isExsit = await noticeGroupRepository.ExistsAsync(x => (x.NoticeGroupId!=model.NoticeGroupId) && x.OrderId == model.OrderId);
            if (isExsit)
            {
                throw new InfinityInvalidDataException("Serial no. already exists.");
            }

            NoticeGroup noticeGroup = ObjectConverter<NoticeGroupModel, NoticeGroup>.Convert(model);
            if (noticeGroupId > 0)
            {
                noticeGroup = await noticeGroupRepository.FindOneAsync(x => x.NoticeGroupId == noticeGroupId);
                if (noticeGroup == null)
                {
                    throw new InfinityNotFoundException("Notice found!");
                }
                noticeGroup.ModifiedBy = model.ModifiedBy;
                noticeGroup.ModifiedDate = DateTime.Now;
            }
            else
            {
                noticeGroup.CreadedBy = model.CreadedBy;
                noticeGroup.CreatedDate = DateTime.Now;
            }
            noticeGroup.Title = model.Title;
            noticeGroup.ImagePath = model.ImagePath;
            noticeGroup.OrderId = model.OrderId;
            noticeGroup.Remarks = model.Remarks;
            noticeGroup.IsActive = model.IsActive;
            await noticeGroupRepository.SaveAsync(noticeGroup);
            actionLogService.SaveActionLog(noticeGroup);
            model.NoticeGroupId = noticeGroup.NoticeGroupId;
            return model;
        }

        public async Task<bool> DeleteNoticeGroup(int noticeGroupId)
        {
            if (noticeGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            NoticeGroup noticeGroup = await noticeGroupRepository.FindOneAsync(x => x.NoticeGroupId == noticeGroupId);
            if (noticeGroup == null)
            {
                throw new InfinityNotFoundException("NoticeGroup not found");
            }
            else
            {
                return await noticeGroupRepository.DeleteAsync(noticeGroup);
            }
        }

        public async Task<List<SelectModel>> GetNoticeGroupSelectModel()
        {
            List<NoticeGroup> noticeGroups = await noticeGroupRepository.Where(x => x.IsActive).ToListAsync();
            List<SelectModel> selectModels = noticeGroups.Select(x => new SelectModel
            {
                Text = x.Title,
                Value = x.NoticeGroupId
            }).ToList();

            return selectModels;
        }

        public async Task<List<NoticeDetailModel>> GetNoticeDetails(int noticeSubGroupId)
        {
            if (noticeSubGroupId==0)
            {
                throw new InfinityNotFoundException("Invalid request !");
            }
            List<NoticeDetail> noticeDetails = await noticeDetailRepository.FilterWithInclude(x => x.NoticeSubGroupId == noticeSubGroupId && x.IsActice && x.StartDate <= DateTime.Now && x.ExpireDate>=DateTime.Now, "NoticeSubGroup").ToListAsync();
            return ObjectConverter<NoticeDetail, NoticeDetailModel>.ConvertList(noticeDetails).ToList();
        }
    }
}
