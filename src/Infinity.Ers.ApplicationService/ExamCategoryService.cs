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
    public class ExamCategoryService : IExamCategoryService
    {
        private readonly ErsBaseRepository<ExamCategory> _examCategoryRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ExamCategoryService(IActionLogService actionLogService,ErsBaseRepository<ExamCategory> examCategoryRepository)
        {
            _examCategoryRepository = examCategoryRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }
        public List<ExamCategoryModel> GetExamCategories(int pageSize, int pageNumber,string searchText, out int total)
        {
            
            IQueryable<ExamCategory> examCategories = _examCategoryRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.ExamCategoryCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = examCategories.Count();
            examCategories = examCategories.OrderBy(x => x.ExamCategoryCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<ExamCategoryModel> models = ObjectConverter<ExamCategory, ExamCategoryModel>.ConvertList(examCategories.ToList()).ToList();
            return models;
        }

        public async Task<ExamCategoryModel> GetExamCategory(int examCategoryId)
        {
            if (examCategoryId <= 0)
            {
                return new ExamCategoryModel();
            }
            ExamCategory examCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryId == examCategoryId);
            if (examCategory == null)
            {
                throw new InfinityNotFoundException("Exam Category Not Found!");
            }
            ExamCategoryModel model = ObjectConverter<ExamCategory, ExamCategoryModel>.Convert(examCategory);
            return model;
        }

        public async Task<ExamCategoryModel> SaveExamCategory(int examCategoryId, ExamCategoryModel model)
        {

            bool isExist = await _examCategoryRepository.ExistsAsync(x => (x.ExamCategoryCode == model.ExamCategoryCode || x.Name == model.Name) && x.ExamCategoryId != model.ExamCategoryId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Exam category data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Exam Category Data Missing");
            }
            ExamCategory examCategory = ObjectConverter<ExamCategoryModel, ExamCategory>.Convert(model);
            if (examCategoryId > 0)
            {
                examCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryId == examCategoryId);
                if (examCategory == null)
                {
                    throw new InfinityNotFoundException("Exam Category Not Found!");
                }
                examCategory.ModifiedBy = model.ModifiedBy;
                examCategory.ModifiedDate = DateTime.Now;
            }
            else
            {
                examCategory.CreatedBy = model.CreatedBy;
                examCategory.CreatedDate = DateTime.Now;
                examCategory.IsActive = true;
            }
            examCategory.ExamCategoryCode = model.ExamCategoryCode;
            examCategory.BoardType = model.BoardType;
            examCategory.Name = model.Name;
            examCategory.Description = model.Description;
            appCache.Remove(DataCashe.Exam_Category_Get_Exam_Category_Select_Models);
            await _examCategoryRepository.SaveAsync(examCategory);
            actionLogService.SaveActionLog(examCategory);
            model.ExamCategoryId = examCategory.ExamCategoryId;
            return model;
        }
        public async Task<bool> DeleteExamCategory(int examCategoryId)
        {
            if (examCategoryId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request!");
            }
            ExamCategory examCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryId == examCategoryId);
            if (examCategory == null)
            {
                throw new InfinityNotFoundException("Exam Category Not Found!");
            }
            else
            {
                appCache.Remove(DataCashe.Exam_Category_Get_Exam_Category_Select_Models);
                return await _examCategoryRepository.DeleteAsync(examCategory);
            }
        }

        public List<SelectModel> GetExamCategories()
        {
            List<ExamCategory> models = _examCategoryRepository.AsQueryable().ToList();
            return models.Select(x => new SelectModel { Text = x.Name, Value = x.ExamCategoryId }).ToList();
        }

        public async Task<List<SelectModel>> GetExamCategorySelectModels()
        {
            IQueryable<ExamCategory> queryable = _examCategoryRepository.Where(x => x.IsActive).OrderBy(x => x.ExamCategoryCode);
            List<ExamCategory> examCategories = await appCache.GetOrAddAsync(DataCashe.Exam_Category_Get_Exam_Category_Select_Models, () => queryable.ToListAsync());
            List<SelectModel> selectModels = examCategories.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.ExamCategoryCode),
                Value = x.ExamCategoryId
            }).ToList();
            return selectModels;
        }
    }
}
