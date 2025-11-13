using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public interface IServiceFeeService
    {
        Task<double> GetServiceFeeByPeriod(int period);
        List<ServiceFeeModel> GetServiceFees(int ps, int pn, string qs, out int total);
        Task<ServiceFeeModel> GetServiceFee(int serviceFeeId);
        Task<ServiceFeeModel> SaveServiceFee(int v, ServiceFeeModel model);
        Task<bool> DeleteServiceFee(int serviceFeeId);
        Task<bool> SaveRegFee(RegistrationFeeModel model);
    }
}
