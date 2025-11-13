using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IApplicantService
    {
        Task<ApplicantModel> GetApplicant();
        Task<ApplicantModel> SaveApplicant(ApplicantModel model, EducationBoardResult result);
        Task<ApplicantModel> SaveApplicant(ApplicantModel model);
        Object GetApplicantDashboard();
        byte[] DownloadResume();
        object GetResults();
        object GetCadreResults();
        bool IsExistSscResult(Guid userId, int v);
    }
}
