using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ISeatPlanDetailService
    {
        List<SeatPlanDetailModel> GetSeatPlanDetails(int basicSeatPlanId);
        Task<SeatPlanDetailModel> GetSeatPlanDetail(long seatPlanDetailId);
        Task<SeatPlanDetailModel> SaveSeatPlanDetail(int seatPlanDetailId, SeatPlanDetailModel model);
        Task<bool> DeleteSeatPlanDetail(int seatPlanDetailId);
        object GetNonCadreSeatPlan();
        object GetCadreSeatPlan();
        byte[] DownloadCenterDetail(int seatPlandetailId);
        //byte[] DownloadSeatPlanDetail();
        //object GetSeatPlanDetail();

        //object GetCadreSeatPlans();
        //Task<List<SelectModel>> GetCircularDetailSelectModelByCircular(int circularId);
    }
}
