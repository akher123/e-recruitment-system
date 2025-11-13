using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ExamTypeService : IExamTypeService
    {
        private readonly ErsBaseRepository<ExamType> examTypeRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ExamTypeService(IActionLogService actionLogService,ErsBaseRepository<ExamType> examTypeRepository)
        {
            this.examTypeRepository = examTypeRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }
        public List<ExamTypeModel> GetExamTypes(int pageSize, int pageNumber,string searchText, out int total)
        {
            IQueryable<ExamType> examtypes = examTypeRepository
                .FilterWithInclude(x => x.IsActive
               && ((x.Name.Contains(searchText)
               || String.IsNullOrEmpty(searchText))
               || (x.ExamTypeCode.Contains(searchText)
               || String.IsNullOrEmpty(searchText))));
            total = examtypes.Count();
            examtypes = examtypes.OrderBy(x => x.ExamTypeCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);

            List<ExamTypeModel> models = ObjectConverter<ExamType, ExamTypeModel>.ConvertList(examtypes.ToList()).ToList();
            return models;
        }

        public async Task<ExamTypeModel> GetExamType(int examTypeId)
        {
            if (examTypeId<=0)
            {
                return new ExamTypeModel();
            }
            ExamType examType = await examTypeRepository.FindOneAsync(x => x.ExamTypeId == examTypeId);
            if (examType == null)
            {
                throw new InfinityNotFoundException("Exam Type not found");
            }
            ExamTypeModel model = ObjectConverter<ExamType, ExamTypeModel>.Convert(examType);
            return model;
        }


        public async Task<ExamTypeModel> SaveExamType(int examTypeId, ExamTypeModel model)
        {
            bool isExist = await examTypeRepository.ExistsAsync(x => (x.ExamTypeCode == model.ExamTypeCode || x.Name == model.Name) && x.ExamTypeId != model.ExamTypeId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Exam type data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Exam Type data missing");
            }
            ExamType examType = ObjectConverter<ExamTypeModel, ExamType>.Convert(model);
            if (examTypeId>0)
            {
                examType = await examTypeRepository.FindOneAsync(x => x.ExamTypeId == examTypeId);
                if (examType == null)
                {
                    throw new InfinityNotFoundException("Exam Type not found !");
                }
                examType.ModifiedDate = DateTime.Now;
                examType.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                examType.CreatedDate = DateTime.Now;
                examType.CreatedBy = model.CreatedBy;
                examType.IsActive = true;
            }
            examType.ExamTypeCode = model.ExamTypeCode;
            examType.Name = model.Name;
            examType.Remarks = model.Remarks;
            appCache.Remove(DataCashe.Exam_Type_Get_Exam_Type_Select_Models);
            await examTypeRepository.SaveAsync(examType);
            actionLogService.SaveActionLog(examType);
            model.ExamTypeId = examType.ExamTypeId;
            return model;
        }
        public async Task<bool> DeleteExamType(int examTypeId)
        {

            if (examTypeId<0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            ExamType examType = await examTypeRepository.FindOneAsync(x => x.ExamTypeId == examTypeId);
            if (examType == null)
            {
                throw new InfinityNotFoundException("Exam Type not found");
            }
            else
            {
                appCache.Remove(DataCashe.Exam_Type_Get_Exam_Type_Select_Models);
                return await examTypeRepository.DeleteAsync(examType);
            }
        }

        public async Task<List<SelectModel>> GetExamTypeSelectModels()
        {
            List<ExamType> examTypes = await examTypeRepository.Where(x => x.IsActive).OrderBy(x => x.ExamTypeCode).ToListAsync();   
            List<SelectModel> selectModels = examTypes.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.ExamTypeCode),
                Value = x.ExamTypeId
            }).ToList();
            return selectModels;
        }
    }
}