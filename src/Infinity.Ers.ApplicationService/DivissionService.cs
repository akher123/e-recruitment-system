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
    public class DivissionService : IDivissionService
    {
        private readonly IErsBaseRepository<Divission> _divissionBaseRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public DivissionService(IActionLogService actionLogService,IErsBaseRepository<Divission> divissionBaseRepository)
        {
            _divissionBaseRepository = divissionBaseRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<DivissionModel> GetDivissions(int pageSize, int pageNumber, string queryText, out int total)
        {
            IQueryable<Divission> divissions = _divissionBaseRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(queryText))
                || string.IsNullOrEmpty(queryText)
                || x.DivissionCode.Contains(queryText)
                || string.IsNullOrEmpty(queryText)));
            total = divissions.Count();
            divissions = divissions.OrderBy(x => x.DivissionCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<DivissionModel> models = ObjectConverter<Divission, DivissionModel>.ConvertList(divissions.ToList()).ToList();
            return models;
        }

        public async Task<DivissionModel> GetDivission(int divissionId)
        {
            if (divissionId == 0)
            {
                return new DivissionModel();
            }
            Divission divission = await _divissionBaseRepository.FindOneAsync(x => x.DivissionId == divissionId);
            if (divission == null)
            {
                throw new InfinityNotFoundException("Divission not found");
            }
            DivissionModel model = ObjectConverter<Divission, DivissionModel>.Convert(divission);
            return model;
        }

        public async Task<DivissionModel> SaveDivission(int divissionId, DivissionModel model)
        {
            bool isExist = await _divissionBaseRepository.ExistsAsync(x => (x.DivissionCode == model.DivissionCode || x.Name == model.Name) && x.DivissionId != model.DivissionId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Divission data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Divission data missing");
            }
            Divission divission = ObjectConverter<DivissionModel, Divission>.Convert(model);
            if (divissionId > 0)
            {
                divission = await _divissionBaseRepository.FindOneAsync(x => x.DivissionId == divissionId);
                if (divission == null)
                {
                    throw new InfinityNotFoundException("Divission not found !");
                }
                divission.ModifiedDate = DateTime.Now;
                divission.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                divission.CreatedDate = DateTime.Now;
                divission.CreatedBy = model.CreatedBy;
                divission.IsActive = true;
            }
            divission.DivissionCode = model.DivissionCode;
            divission.Name = model.Name;
            divission.RegNoFrom = model.RegNoFrom;
            divission.RegNoTo = model.RegNoTo;
            appCache.Remove(DataCashe.Division_Get_Division_Select_Model);
            await _divissionBaseRepository.SaveAsync(divission);
            actionLogService.SaveActionLog(divission);
            model.DivissionId = divission.DivissionId;
            return model;
        }
        public async Task<bool> DeleteDivission(int divissionId)
        {

            if (divissionId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Divission divission = await _divissionBaseRepository.FindOneAsync(x => x.DivissionId == divissionId);
            if (divission == null)
            {
                throw new InfinityNotFoundException("Divission not found");
            }
            else
            {
                appCache.Remove(DataCashe.Division_Get_Division_Select_Model);
                return await _divissionBaseRepository.DeleteAsync(divission);
            }
        }


        public async Task<List<SelectModel>> GetDivissionSelectModels()
        {
            IQueryable<Divission> queryable = _divissionBaseRepository.Where(x => x.IsActive).OrderBy(x => x.DivissionCode);
            List<Divission> divissions = await appCache.GetOrAddAsync(DataCashe.Division_Get_Division_Select_Model, () => queryable.ToListAsync());
            List<SelectModel> selectModels = divissions.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.DivissionCode),
                Value = x.DivissionId
            }).ToList();
            return selectModels;
        }

    }
}
