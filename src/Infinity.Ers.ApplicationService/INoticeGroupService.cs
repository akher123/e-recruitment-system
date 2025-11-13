using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface INoticeGroupService
    {
        List<NoticeGroupModel>GetNoticeGroups();
        List<NoticeGroupModel> GetNoticeGroups(int ps, int pn, string qs, out int total);
        Task<NoticeGroupModel> SaveNoticeGroup(int v, NoticeGroupModel model);
        Task<bool> DeleteNoticeGroup(int noticeGroupId);
        Task<NoticeGroupModel> GetNoticeGroup(int noticeGroupId);
        Task<List<SelectModel>> GetNoticeGroupSelectModel();
        Task<List<NoticeDetailModel>> GetNoticeDetails(int noticeSubGroupId);
    }
}
