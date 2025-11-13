using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IResultService
    {
        List<ResultModel> GetResults(int pageSize, int pageNumber, string searchText, out int total);
        Task<ResultModel> GetResult(int resultId);
        Task<ResultModel> SaveResult(int resultId, ResultModel model);
        Task<bool> DeleteResult(int resultId);
        Task<List<CodeSelectModel>> ResultsSelectModel(int examcategoryId);
    }
}
