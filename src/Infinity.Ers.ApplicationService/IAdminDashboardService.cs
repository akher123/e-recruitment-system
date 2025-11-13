using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public interface IAdminDashboardService
    {
        object GetCadreCircular();
        object GetCadreCircularDetails(long circularId);
        object GetNonCadreCircular();
        object GetNonCadreCircularDetails(long circularDetailId);
        object GetTotalRegisteredApplicants();
        object GetNotifications();
    }
}
