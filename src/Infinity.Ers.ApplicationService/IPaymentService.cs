using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IPaymentService
    {
        Object GetNonCadreUnpaidApplications();
        Object GetCadreUnpaidApplications();
        Task<int> NonCadrePayment(ApplicationStoreModel model);
        Task<int> CadrePayment(ApplicationStoreModel model);
    }
}
