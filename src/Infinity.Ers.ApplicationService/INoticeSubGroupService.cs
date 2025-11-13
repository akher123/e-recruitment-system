using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface INoticeSubGroupService
    {
        List<NoticeSubGroupModel> GetNoticeSubGroups(int ps, int pn, string qs, out int total);
        Task<NoticeSubGroupModel> GetNoticeSubGroup(int noticeSubGroupId);
        Task<NoticeSubGroupModel> SaveNoticeSubGroup(int v, NoticeSubGroupModel model);
        Task<bool> DeleteNoticeSubGroup(int noticeSubGroupId);
    }
}
