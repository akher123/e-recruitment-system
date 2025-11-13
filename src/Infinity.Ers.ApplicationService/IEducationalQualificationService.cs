using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IEducationalQualificationService
    {
        List<EducationQualificationModel> GetEducationalQualifications();
        Task<EducationQualificationModel> GetEducationalQualification(int educationQualificationId);
        Task<EducationQualificationModel> SaveEducationQualification(int educationQualificationId, EducationQualificationModel model);
        Task<bool> DeleteEducationalQualification(int educationQualificationId);
        List<SelectModel> GetYearSelectModel();
        List<SelectModel> GetDurationSelectModel();
    }
}
