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
    public class FreedomFighterService : IFreedomFighterService
    {
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        private readonly ErsBaseRepository<FreedomFighter> _freedomFighterRepository;
        public FreedomFighterService(IActionLogService actionLogService, ErsBaseRepository<FreedomFighter> freedomFighterRepository)
        {
            _freedomFighterRepository = freedomFighterRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }


        public List<FreedomFighterModel> GetFreedomFighters(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<FreedomFighter> freedomFighters = _freedomFighterRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.FreedomFighterCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = freedomFighters.Count();
            freedomFighters = freedomFighters.OrderBy(x => x.FreedomFighterCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<FreedomFighterModel> models = ObjectConverter<FreedomFighter, FreedomFighterModel>.ConvertList(freedomFighters.ToList()).ToList();
            return models;
        }

        public async Task<FreedomFighterModel> GetFreedomFighter(int freedomFighterId)
        {
            if (freedomFighterId <= 0)
            {
                return new FreedomFighterModel();
            }
            FreedomFighter freedomFighter = await _freedomFighterRepository.FindOneAsync(x => x.FreedomFighterId == freedomFighterId);
            if (freedomFighter == null)
            {
                throw new InfinityNotFoundException("Freedom Fighter not Found!");
            }
            FreedomFighterModel model = ObjectConverter<FreedomFighter, FreedomFighterModel>.Convert(freedomFighter);
            return model;
        }

        public async Task<FreedomFighterModel> SaveFreedomFighter(int freedomFighterId, FreedomFighterModel model)
        {
            bool isExist = await _freedomFighterRepository.ExistsAsync(x => (x.FreedomFighterCode == model.FreedomFighterCode || x.Name == model.Name) && x.FreedomFighterId != model.FreedomFighterId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Freedom fighter data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Freedom Fighter data missing");
            }
            FreedomFighter freedomFighter = ObjectConverter<FreedomFighterModel, FreedomFighter>.Convert(model);
            if (freedomFighterId > 0)
            {
                freedomFighter = await _freedomFighterRepository.FindOneAsync(x => x.FreedomFighterId == freedomFighterId);
                if (freedomFighter == null)
                {
                    throw new InfinityNotFoundException("Freedom Fighter not found!");
                }
                freedomFighter.ModifiedBy = model.ModifiedBy;
                freedomFighter.ModifiedDate = DateTime.Now;
            }
            else
            {
                freedomFighter.CreatedBy = model.CreatedBy;
                freedomFighter.CreatedDate = DateTime.Now;
                freedomFighter.IsActive = true;
            }
            freedomFighter.FreedomFighterCode = model.FreedomFighterCode;
            freedomFighter.Name = model.Name;
            appCache.Remove(DataCashe.FreedomFighter_Get_Freedom_Fighter_Select_Models);
            await _freedomFighterRepository.SaveAsync(freedomFighter);
            actionLogService.SaveActionLog(freedomFighter);
            model.FreedomFighterId = freedomFighter.FreedomFighterId;
            return model;

        }

        public async Task<bool> DeleteFreedomFighter(int freedomFighterId)
        {
            if (freedomFighterId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            FreedomFighter freedomFighter = await _freedomFighterRepository.FindOneAsync(x => x.FreedomFighterId == freedomFighterId);
            if (freedomFighter == null)
            {
                throw new InfinityNotFoundException("FreedomFighter not found");
            }
            else
            {
                appCache.Remove(DataCashe.FreedomFighter_Get_Freedom_Fighter_Select_Models);
                return await _freedomFighterRepository.DeleteAsync(freedomFighter);
            }

        }

        public async Task<List<SelectModel>> GetFreedomFighterSelectModels()
        {
            List<FreedomFighter> models = await appCache.GetOrAddAsync(DataCashe.FreedomFighter_Get_Freedom_Fighter_Select_Models, () => _freedomFighterRepository.Where(x => x.IsActive).ToListAsync());
            return models.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.FreedomFighterCode),
                Value = x.FreedomFighterId
            }).ToList();
        }
    }
}
