using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IApplicantResultService
    {
        List<ApplicantResultModel> GetApplicantResults(int ps, int pn, string qs, out int total);
        Task<ApplicantResultModel> GetApplicantResult(int applicantResultId);
        Task<ApplicantResultModel> SaveApplicantResult(int v, ApplicantResultModel model);
        Task<bool> ProcessOneApplicantResult(int applicantResultId);
        List<TempResultModel> GetTempApplicantResult(int applicantResultId);
        bool ProcessFinalApplicantResult(int applicantResultId);
        Task<bool> DeleteApplicantResult(int applicantResultId);
    }
}
