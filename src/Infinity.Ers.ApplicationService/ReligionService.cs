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
    public class ReligionService : IReligionService
    {
        private readonly ErsBaseRepository<Religion> _religionRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ReligionService(IActionLogService actionLogService,ErsBaseRepository<Religion> religionRepository)
        {
            _religionRepository = religionRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;

        }
        public List<ReligionModel> GetReligions(int ps, int pn, string searchText, out int total)
        {
            IQueryable<Religion> religions = _religionRepository
              .FilterWithInclude(x => x.Name.Contains(searchText)
              || String.IsNullOrEmpty(searchText)
              || (x.Code.Contains(searchText)
              || String.IsNullOrEmpty(searchText)));
            total = religions.Count();
            religions = religions.OrderBy(x => x.Code).Skip((pn - 1) * ps).Take(ps);

            List<ReligionModel> models = ObjectConverter<Religion, ReligionModel>.ConvertList(religions.ToList()).ToList();
            return models;
        }
        public async Task<ReligionModel> GetReligion(int religionId)
        {
            if (religionId <= 0)
            {
                return new ReligionModel();
            }
            Religion religion = await _religionRepository.FindOneAsync(x => x.ReligionId == religionId);
            if (religion == null)
            {
                throw new InfinityNotFoundException("Religion not Found!!");
            }
            ReligionModel model = ObjectConverter<Religion, ReligionModel>.Convert(religion);
            return model;
        }
        public async Task<ReligionModel> SaveReligion(int religionId, ReligionModel model)
        {

            bool isExist = await _religionRepository.ExistsAsync(x => (x.Code == model.Code || x.Name == model.Name) && x.ReligionId != model.ReligionId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Religion data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Religion data missing");
            }
            Religion religion = ObjectConverter<ReligionModel, Religion>.Convert(model);
            if (religionId > 0)
            {
                religion = await _religionRepository.FindOneAsync(x => x.ReligionId == religionId);
                if (religion == null)
                {
                    throw new InfinityNotFoundException("Religion not found!");
                }
            }

            religion.Code = model.Code;
            religion.Name = model.Name;
            religion.Description = model.Description;
            await _religionRepository.SaveAsync(religion);
            actionLogService.SaveActionLog(religion);
            model.ReligionId = religion.ReligionId;
            return model;
        }
        public async Task<bool> DeleteReligion(int religionId)
        {
            if (religionId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Religion religion = await _religionRepository.FindOneAsync(x => x.ReligionId == religionId);
            if (religion == null)
            {
                throw new InfinityNotFoundException("Religion not found");
            }
            else
            {
                return await _religionRepository.DeleteAsync(religion);
            }
        }

        public async Task<List<SelectModel>> GetReligionSelectModels()
        {
            List<Religion> religions = await appCache.GetOrAddAsync("get-religion-selec-models", ()=> _religionRepository.AsQueryable().ToListAsync());
            return religions.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.Code),
                Value = x.ReligionId
            }).ToList();
        }
    }
}
