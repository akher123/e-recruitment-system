using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ExamInstituteService : IExamInstituteService
    {
        private readonly ErsBaseRepository<ExamInstitute> _examInstituteRepository;
        private readonly ErsBaseRepository<District> _districtRepository;
        private readonly ErsBaseRepository<Upazilla> _upazilaRepository;
        private readonly IActionLogService actionLogService;
        public ExamInstituteService(IActionLogService actionLogService,ErsBaseRepository<ExamInstitute> examInstituteRepository, ErsBaseRepository<District> districtRepository, ErsBaseRepository<Upazilla> upazilaRepository)
        {
            _examInstituteRepository = examInstituteRepository;
            _districtRepository = districtRepository;
            _upazilaRepository = upazilaRepository;
            this.actionLogService = actionLogService;
        }

        public List<ExamInstituteModel> GetExamInstitutes(int ps, int pn, string qs, out int total)
        {
            IQueryable<ExamInstitute> examInstitutes = _examInstituteRepository
               .FilterWithInclude(x => x.IsActive && ((x.Name.Contains(qs) || String.IsNullOrEmpty(qs)) || (x.Code.Contains(qs) || String.IsNullOrEmpty(qs)) || (x.Divission.Name.Contains(qs) || x.Divission.DivissionCode.Contains(qs)) || (x.District.Name.Contains(qs) || x.District.DistrictCode.Contains(qs)) || (x.Upazilla.Name.Contains(qs) || x.Upazilla.UpazillaCode.Contains(qs))), "Divission", "District", "Upazilla");
            total = examInstitutes.Count();
            examInstitutes = examInstitutes.OrderBy(x => x.Divission.DivissionCode).Skip((pn - 1) * ps).Take(ps);
            List<ExamInstituteModel> models = ObjectConverter<ExamInstitute, ExamInstituteModel>.ConvertList(examInstitutes.ToList()).ToList();
            return models;
        }

        public async Task<ExamInstituteModel> GetExamInstitute(long examInstituteId)
        {
            if (examInstituteId <= 0)
            {
                return new ExamInstituteModel();
            }
            ExamInstitute examInstitute = await _examInstituteRepository.FindOneAsync(x => x.ExamInstituteId == examInstituteId);
            if (examInstitute == null)
            {
                throw new InfinityNotFoundException("Examination Institute not Found!!");
            }
            ExamInstituteModel model = ObjectConverter<ExamInstitute, ExamInstituteModel>.Convert(examInstitute);
            return model;
        }

        public async Task<ExamInstituteModel> SaveExamInstitute(int examInstituteId, ExamInstituteModel model)
        {
            bool isExist = await _examInstituteRepository.ExistsAsync(x => (x.Code == model.Code || x.Name == model.Name) && x.ExamInstituteId != model.ExamInstituteId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Examination Institute data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Examination Institute data missing");
            }
            ExamInstitute examInstitute = ObjectConverter<ExamInstituteModel, ExamInstitute>.Convert(model);
            if (examInstituteId > 0)
            {
                examInstitute = await _examInstituteRepository.FindOneAsync(x => x.ExamInstituteId == examInstituteId);
                if (examInstitute == null)
                {
                    throw new InfinityNotFoundException("Examination Institute not found!");
                }
                examInstitute.ModifiedBy = model.ModifiedBy;
                examInstitute.ModifiedDate = DateTime.Now;
            }
            else
            {
                examInstitute.CreatedBy = model.CreatedBy;
                examInstitute.CreatedDate = DateTime.Now;
            }
            examInstitute.Code = model.Code;
            examInstitute.Name = model.Name;
            examInstitute.DivisionId = model.DivisionId;
            examInstitute.DistrictId = model.DistrictId;
            examInstitute.UpazilaId = model.UpazilaId;
            examInstitute.IsActive = true;
            await _examInstituteRepository.SaveAsync(examInstitute);
            actionLogService.SaveActionLog(examInstitute);
            model.ExamInstituteId = examInstitute.ExamInstituteId;
            return model;
        }

        public async Task<bool> DeleteExamInstitute(int examInstituteId)
        {
            if (examInstituteId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            ExamInstitute examInstitute = await _examInstituteRepository.FindOneAsync(x => x.ExamInstituteId == examInstituteId);
            if (examInstitute == null)
            {
                throw new InfinityNotFoundException("Examination Institute not found");
            }
            else
            {
                return await _examInstituteRepository.DeleteAsync(examInstitute);
            }
        }

        //public async Task<List<SelectModel>> GetDistrictSelectModelByDivission(int divissionId)
        //{
        //    List<District> districts = await _districtRepository.Where(x => x.IsActive && x.DivissionId == divissionId).OrderBy(x => x.DistrictCode).ToListAsync();
        //    List<SelectModel> selectModels = districts.Select(x => new SelectModel()
        //    {
        //        Text = String.Format("{0}" + "[{1}]", x.Name, x.DistrictCode),
        //        Value = x.DistrictId
        //    }).ToList();
        //    return selectModels;
        //}

        //public async Task<List<SelectModel>> GetUpazilaSelectModelByDistrict(int districtId)
        //{
        //    List<Upazilla> upazillas = await _upazilaRepository.Where(x => x.IsActive && x.DistrictId == districtId).OrderBy(x => x.UpazillaCode).ToListAsync();
        //    List<SelectModel> selectModels = upazillas.Select(x => new SelectModel()
        //    {
        //        Text = String.Format("{0}" + "[{1}]", x.Name, x.UpazillaCode),
        //        Value = x.UpazillaId
        //    }).ToList();
        //    return selectModels;
        //}

        public async Task<List<CodeSelectModel>> GetExamInstitutionSelectModelByUpazila(int upazilaId)
        {
            List<ExamInstitute> examInstitutes = await _examInstituteRepository.Where(x => x.IsActive && x.UpazilaId == upazilaId).OrderBy(x => x.Name).ToListAsync();
            List<CodeSelectModel> selectModels = examInstitutes.Select(x => new CodeSelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.Code),
                Value = x.ExamInstituteId,
                Code = x.Code
            }).ToList();
            return selectModels;
        }
    }
}
