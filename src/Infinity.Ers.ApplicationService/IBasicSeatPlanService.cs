using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IBasicSeatPlanService
    {
        Task<List<BasicSeatPlanModel>> GetBasicSeatPlans();
        Task<BasicSeatPlanModel> GetBasicSeatPlan(int basicSeatPlanId);
        Task<BasicSeatPlanModel> SaveBasicSeatPlan(int basicSeatPlanId, BasicSeatPlanModel model);
        Task<bool> DeleteBasicSeatPlan(int basicSeatPlanId);
        byte[] DownloadSeatPlan(int basicSeatPlanId);
    }
}
