using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IApprovalDetailService
    {
        List<CircularModel> GetProcssCirculars(int circularType);
        List<SelectModel> GetselectProcessModel();
        List<SelectModel> GetProcessSelectModelsByCircular(int circularId);
        Task<ApprovalDetailModel> SaveApprovalDetail(int v, ApprovalDetailModel model);
        ApprovalDetailModel GetApprovalDetailByCircular(int circularId);
    }
}
