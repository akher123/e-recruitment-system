using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface INoticeDetailService
    {
        Task<List<NoticeDetailModel>> GetNoticeDetails(int noticeSubgroupId);
        Task<NoticeDetailModel> GetNoticeDetail(int noticeDetailId);
        Task<NoticeDetailModel> SaveNoticeDetail(int v, NoticeDetailModel model);
        Task<bool> DeleteNoticeDetail(int noticeId);
    }
}
