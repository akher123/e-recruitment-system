using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IExamInstituteService
    {
        List<ExamInstituteModel> GetExamInstitutes(int ps, int pn, string qs, out int total);
        Task<ExamInstituteModel> GetExamInstitute(long examInstituteId);
        Task<ExamInstituteModel> SaveExamInstitute(int v, ExamInstituteModel model);
        Task<bool> DeleteExamInstitute(int examInstituteId);
        //Task<List<SelectModel>> GetDistrictSelectModelByDivission(int divissionId);
        //Task<List<SelectModel>> GetUpazilaSelectModelByDistrict(int districtId);
        Task<List<CodeSelectModel>> GetExamInstitutionSelectModelByUpazila(int upazilaId);
    }
}
