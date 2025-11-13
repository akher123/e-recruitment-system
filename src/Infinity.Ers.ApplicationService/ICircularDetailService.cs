using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ICircularDetailService
    {

        Task<CircularDetailModel> SaveCircularDetail(long circularDetailId, CircularDetailModel model);
        Task<bool> DeleteCircularDetail(long circularDetailId);
        Task<CircularDetailModel> GetCircularDetail(long circularDetailId);
        List<CircularDetailModel> GetCircularDetails(long circularId, int ps, int pn, string qs, out int total);
        Task<List<SelectModel>> GetCircularDetailSelectModelByCircular(int circularId);
 
    }
}
