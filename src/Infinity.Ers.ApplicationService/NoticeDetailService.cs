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
    public class NoticeDetailService : INoticeDetailService
    {
        private readonly IErsBaseRepository<NoticeDetail> noticeDetailRepository;
        private readonly IActionLogService actionLogService;
        public NoticeDetailService(IActionLogService actionLogService,IErsBaseRepository<NoticeDetail> noticeDetailRepository)
        {
            this.noticeDetailRepository = noticeDetailRepository;
            this.actionLogService = actionLogService;
        }


        public async Task<List<NoticeDetailModel>> GetNoticeDetails(int noticeSubGroupId)
        {
            if (noticeSubGroupId == 0)
            {
                throw new InfinityInvalidDataException("Invalid request !");
            }
            List<NoticeDetail> noticeDetails = await noticeDetailRepository.FilterWithInclude(x => x.NoticeSubGroupId == noticeSubGroupId).OrderByDescending(x=>x.NoticeId).ToListAsync();
            return ObjectConverter<NoticeDetail, NoticeDetailModel>.ConvertList(noticeDetails).ToList();
        }

        public Task<NoticeDetailModel> GetNoticeDetail(int noticeDetailId, int noticeSubGroupId)
        {
            throw new NotImplementedException();
        }

        public async Task<NoticeDetailModel> GetNoticeDetail(int noticeDetailId)
        {
            if (noticeDetailId == 0)
            {
                return new NoticeDetailModel() {
                    StartDate = DateTime.Now,
                    ExpireDate=DateTime.Now
                };
            }
            NoticeDetail noticeDetail = await noticeDetailRepository.FindOneAsync(x => x.NoticeId == noticeDetailId);
            if (noticeDetail == null)
            {
                throw new InfinityNotFoundException("Notice Detail not found");
            }
            NoticeDetailModel model = ObjectConverter<NoticeDetail, NoticeDetailModel>.Convert(noticeDetail);
            return model;
        }

        public async Task<NoticeDetailModel> SaveNoticeDetail(int noticeId, NoticeDetailModel model)
        {

            if (model.StartDate>model.ExpireDate)
            {
                throw new InfinityInvalidDataException("Start date should not exceed expire date");
            }
            NoticeDetail noticeDetail = ObjectConverter<NoticeDetailModel, NoticeDetail>.Convert(model);
            if (noticeId > 0)
            {
                noticeDetail = await noticeDetailRepository.FindOneAsync(x => x.NoticeId == noticeId);
                if (noticeDetail == null)
                {
                    throw new InfinityNotFoundException("Notice Detail not found !");
                }
                noticeDetail.ModifiedBy = model.ModifiedBy;
                noticeDetail.ModifiedDate = DateTime.Now;
            }
            else
            {
                noticeDetail.CreadedBy = model.CreadedBy;
                noticeDetail.CreatedDate = DateTime.Now;
            }
            noticeDetail.NoticeGroupId = model.NoticeGroupId;
            noticeDetail.NoticeSubGroupId = model.NoticeSubGroupId;
            noticeDetail.NoticeTitle = model.NoticeTitle;
            noticeDetail.FileName = model.FileName;
            noticeDetail.Remarks = model.Remarks;
            noticeDetail.StartDate = model.StartDate;
            noticeDetail.ExpireDate = model.ExpireDate;
            noticeDetail.IsActice = true;
            await noticeDetailRepository.SaveAsync(noticeDetail);
            actionLogService.SaveActionLog(noticeDetail);
            model.NoticeId = noticeDetail.NoticeId;
            return model;
        }

        public async Task<bool> DeleteNoticeDetail(int noticeId)
        {
            if (noticeId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            NoticeDetail noticeDetail = await noticeDetailRepository.FindOneAsync(x => x.NoticeId == noticeId);
            if (noticeDetail == null)
            {
                throw new InfinityNotFoundException("NoticeDetail not found");
            }
            else
            {
                return await noticeDetailRepository.DeleteAsync(noticeDetail);
            }
        }
    }
}
