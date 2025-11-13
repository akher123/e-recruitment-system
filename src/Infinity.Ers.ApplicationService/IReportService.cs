

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public  interface IReportService
    {
        byte[] GetReportData(int reportId, string format);
        DataTable GetApplicants();
        byte[] GetEligiblePostReport(int circularId, string appicantId, bool estatus, string format);
        DataTable GetCircularWiseApplicantListDataBaseFile(int circularId, int circularDetailId);
        byte[] GetCircularWiseApplicationSummary(int circularId, string format);
        byte[] GetNonCircularWiseApplicationsStatus(int circularId, string v);
    }
}

