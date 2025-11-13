using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ExaminationService : IExaminationService
    {
        private readonly ErsBaseRepository<Examination> _examinationRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ExaminationService(IActionLogService actionLogService, ErsBaseRepository<Examination> examinationRepository)
        {
            _examinationRepository = examinationRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }

        public List<ExaminationModel> GetExaminations(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Examination> examinations = _examinationRepository.FilterWithInclude(x => x.IsActive && ((x.Name.Contains(searchText) || String.IsNullOrEmpty(searchText)) || (x.ExamCategory.Name.Contains(searchText) || String.IsNullOrEmpty(searchText))), "ExamCategory");
            total = examinations.Count();
            examinations = examinations.OrderBy(x => x.ExaminationId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<ExaminationModel> models = ObjectConverter<Examination, ExaminationModel>.ConvertList(examinations.ToList()).ToList();
            return models;
        }
        public async Task<ExaminationModel> GetExamination(int examinationId)
        {
            if (examinationId == 0)
            {
                return new ExaminationModel();
            }
            Examination examination = await _examinationRepository.FindOneAsync(x => x.ExaminationId == examinationId);
            if (examination == null)
            {
                throw new InfinityNotFoundException("Examination not found !");
            }
            return ObjectConverter<Examination, ExaminationModel>.Convert(examination);
        }
        public async Task<ExaminationModel> SaveExamination(int examinationId, ExaminationModel model)
        {

            bool isExist = await _examinationRepository.ExistsAsync(x => (x.ExamCategoryId == model.ExamCategoryId) && (x.ExaminationCode == model.ExaminationCode || x.Name == model.Name) && x.ExaminationId != model.ExaminationId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Examination data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Examination data missing");
            }
            Examination examination = ObjectConverter<ExaminationModel, Examination>.Convert(model);
            if (examinationId > 0)
            {
                examination = await _examinationRepository.FindOneAsync(x => x.ExaminationId == examinationId);
                if (examination == null)
                {
                    throw new InfinityNotFoundException("Examination not found!");
                }
                examination.ModifiedBy = model.ModifiedBy;
                examination.ModifiedDate = DateTime.Now;
            }
            else
            {
                examination.CreatedBy = model.CreatedBy;
                examination.CreatedDate = DateTime.Now;
                examination.IsActive = true;
            }
            examination.ExaminationCode = model.ExaminationCode;
            examination.Name = model.Name;
            examination.ExamCategoryId = model.ExamCategoryId;
            appCache.Remove(DataCashe.Examination_Get_Examination_Select_Models);
            await _examinationRepository.SaveAsync(examination);
            actionLogService.SaveActionLog(examination);
            model.ExaminationId = examination.ExaminationId;
            return model;
        }
        public async Task<bool> DeleteExamination(int examinationId)
        {
            if (examinationId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Examination examination = await _examinationRepository.FindOneAsync(x => x.ExaminationId == examinationId);
            if (examination == null)
            {
                throw new InfinityNotFoundException("Examination not found!");
            }
            else
            {
                appCache.Remove(DataCashe.Examination_Get_Examination_Select_Models);
                return await _examinationRepository.DeleteAsync(examination);
            }
        }

        public List<SelectModel> GetExaminations()
        {
            List<Examination> examinations = _examinationRepository.AsQueryable().ToList();
            return examinations.Select(x => new SelectModel { Text = x.Name, Value = x.ExaminationId }).ToList();
        }

        public async Task<List<SelectModel>> GetExaminationSelectModelByExamCategory(int examCategoryId)
        {
            IQueryable<Examination> queryable = _examinationRepository.Where(x => x.IsActive && x.ExamCategoryId == examCategoryId).OrderBy(x => x.ExaminationCode);
            List<Examination> examinations = await queryable.ToListAsync();
            List<SelectModel> selectModels = examinations.Select(x => new SelectModel()
            {
                Text = String.Format("{0} [{1}]", x.Name, x.ExaminationCode),
                Value = x.ExaminationId
            }).ToList();

            return selectModels;
        }
    }
}
