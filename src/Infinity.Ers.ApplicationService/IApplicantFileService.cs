using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public  interface IApplicantFileService
    {
        Task<ApplicantFileModel> SaveAppicantFile(ApplicantFileModel model);
        Task<ApplicantFileModel> GetApplicantFile(int fileType);
    }
}
