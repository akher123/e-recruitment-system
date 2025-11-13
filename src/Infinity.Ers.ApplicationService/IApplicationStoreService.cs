using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IApplicationStoreService
    {
        Task<bool> SaveApplication(int applicationId, ApplicationStoreModel model);
        object GetNonCadreApplicationList();
        object GetCadreApplicationList();
        byte[] DownloadNonCadreApplicationForm(long applicationId, long circularDetailId);
        byte[] DownloadCadreApplicationForm(long applicationId);
        object GetNonCadreAdmitCard();
        byte[] DownloadNonCadreAdmitCard(long applicationId);
        object GetCadreAdmitCard();
        byte[] DownloadCadreAdmitCard(long applicationId);
    }
}

