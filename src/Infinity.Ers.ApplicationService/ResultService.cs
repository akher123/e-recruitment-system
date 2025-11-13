using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class ResultService : IResultService
    {
        private readonly ErsBaseRepository<Result> _resultRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ResultService(IActionLogService actionLogService,ErsBaseRepository<Result> resultRepository)
        {
            _resultRepository = resultRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<ResultModel> GetResults(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Result> results = _resultRepository.FilterWithInclude(x => x.IsActive
               && ((x.Name.Contains(searchText)
               || String.IsNullOrEmpty(searchText))
               || (x.ResultCode.Contains(searchText)
               || String.IsNullOrEmpty(searchText))), "ExamCategory");

            total = results.Count();
            results = results.OrderBy(x => x.ResultId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            return ObjectConverter<Result, ResultModel>.ConvertList(results.ToList()).ToList();
        }
        public async Task<ResultModel> GetResult(int resultId)
        {
            if (resultId == 0)
            {
                return new ResultModel();
            }
            Result result = await _resultRepository.FindOneAsync(x => x.ResultId == resultId);
            if (result == null)
            {
                throw new InfinityNotFoundException("Result not found !");
            }
            return ObjectConverter<Result, ResultModel>.Convert(result);
        }

        public async Task<ResultModel> SaveResult(int resultId, ResultModel model)
        {
            bool isExist = await _resultRepository.ExistsAsync(x =>(x.ExamCategoryId==model.ExamCategoryId) && (x.ResultCode == model.ResultCode || x.Name == model.Name) && x.ResultId != model.ResultId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Result data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Result data missing");
            }
            Result result = ObjectConverter<ResultModel, Result>.Convert(model);
            if (resultId > 0)
            {
                result = await _resultRepository.FindOneAsync(x => x.ResultId == resultId);
                if (result == null)
                {
                    throw new InfinityNotFoundException("Result not found!");
                }
                result.ModifiedBy = model.ModifiedBy;
                result.ModifiedDate = DateTime.Now;
            }
            else
            {
                result.CreatedBy = model.CreatedBy;
                result.CreatedDate = DateTime.Now;
                result.IsActive = true;
            }
            result.ResultCode = model.ResultCode;
            result.Name = model.Name;
            result.Description = model.Description;
         
            await _resultRepository.SaveAsync(result);
            actionLogService.SaveActionLog(result);
            model.ResultId = result.ResultId;
            return model;
        }

        public async Task<bool> DeleteResult(int resultId)
        {
            if (resultId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Result result = await _resultRepository.FindOneAsync(x => x.ResultId == resultId);
            if (result == null)
            {
                throw new InfinityNotFoundException("Result not found!");
            }
            else
            {
             
                return await _resultRepository.DeleteAsync(result);
            }
        }

        public async Task<List<CodeSelectModel>> ResultsSelectModel(int examCategoryId)
        {
            IQueryable<Result> queryable =  _resultRepository.Where(x => x.IsActive && x.ExamCategoryId == examCategoryId).OrderBy(x => x.ResultCode);
            List<Result> results = await queryable.ToListAsync();
            List<CodeSelectModel> resultSelectModels = results.Select(x => new CodeSelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.ResultCode),
                Value = x.ResultId,
                Code=x.ResultCode
            }).ToList();
            return resultSelectModels;
        }
    }
}
