using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class GradeService : IGradeService
    {
        private readonly ErsBaseRepository<Grade> _gradeRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public GradeService(IActionLogService actionLogService,ErsBaseRepository<Grade> gradeRepository)
        {
            _gradeRepository = gradeRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<GradeModel> GetGrades(int pageSize, int pageNumber, string searchText, out int total)
        {
            //IQueryable<Grade> grades = _gradeRepository.AsQueryable();
            IQueryable<Grade> grades = _gradeRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.GradeName.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.GradeCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = grades.Count();
            grades = grades.OrderBy(x => x.GradeCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<GradeModel> models = ObjectConverter<Grade, GradeModel>.ConvertList(grades.ToList()).ToList();
            return models;
        }

        public async Task<GradeModel> GetGrade(int gradeId)
        {
            if (gradeId <= 0)
            {
                return new GradeModel();
            }
            Grade grade = await _gradeRepository.FindOneAsync(x => x.GradeId == gradeId);

            if (grade == null)
            {
                throw new InfinityNotFoundException("Grade not found!");
            }
            GradeModel model = ObjectConverter<Grade, GradeModel>.Convert(grade);
            return model;
        }

        public async Task<GradeModel> SaveGrade(int gradeId, GradeModel model)
        {
            bool isExist = await _gradeRepository.ExistsAsync(x => (x.GradeCode == model.GradeCode || x.GradeName == model.GradeName) && x.GradeId != model.GradeId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Grade data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Grade data missing!");
            }

            Grade grade = ObjectConverter<GradeModel, Grade>.Convert(model);

            if (gradeId > 0)
            {
                grade = await _gradeRepository.FindOneAsync(x => x.GradeId == gradeId);
                if (grade == null)
                {
                    throw new InfinityNotFoundException("Grade not found!");
                }
                grade.ModifedDate = DateTime.Now;
                grade.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                grade.CreatedBy = model.CreatedBy;
                grade.CreatedDate = DateTime.Now;
                grade.IsActive = true;
            }
            grade.GradeName = model.GradeName.ToUpper();
            grade.Description = model.Description;
            grade.GradeCode = model.GradeCode;
            grade.BasicSalary = model.BasicSalary;
            grade.GrossSalary = model.GrossSalary;
            appCache.Remove(DataCashe.Grade_Get_Grade_Select_Models);
            await _gradeRepository.SaveAsync(grade);
            actionLogService.SaveActionLog(grade);
            model.GradeId = grade.GradeId;
            return model;
        }

        public async Task<bool> DeleteGrade(int gradeId)
        {
            if (gradeId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Grade grade = await _gradeRepository.FindOneAsync(x => x.GradeId == gradeId);
            if (grade == null)
            {
                throw new InfinityNotFoundException("Grade not found!");
            }
            else
            {
                appCache.Remove(DataCashe.Grade_Get_Grade_Select_Models);
                return await _gradeRepository.DeleteAsync(grade);
            }
        }

        public async Task<List<SelectModel>> GetGradeSelectModel()
        {
            IQueryable<Grade> queryable =  _gradeRepository.Where(x => x.IsActive);
            List<Grade> grades = await appCache.GetOrAddAsync(DataCashe.Grade_Get_Grade_Select_Models, () => queryable.ToListAsync());
            return grades.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.GradeName, x.GradeCode),
                Value = x.GradeId
            }).ToList();
        }
    }
}
