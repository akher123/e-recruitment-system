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
    public class HandicappedService : IHandicappedService
    {
        private readonly ErsBaseRepository<Handicapped> _handicappedRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public HandicappedService(IActionLogService actionLogService, ErsBaseRepository<Handicapped> handicappedRepository)
        {
            _handicappedRepository = handicappedRepository;
            this.appCache = new CachingService();
            this.actionLogService = actionLogService;
        }
        public List<HandicappedModel> GetHandicappeds(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Handicapped> handicappeds = _handicappedRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.HandicappedCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = handicappeds.Count();
            handicappeds = handicappeds.OrderBy(x => x.HandicappedCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<HandicappedModel> models = ObjectConverter<Handicapped, HandicappedModel>.ConvertList(handicappeds.ToList()).ToList();
            return models;
        }
        public async Task<HandicappedModel> GetHandicapped(int handicappedId)
        {
            if (handicappedId <= 0)
            {
                return new HandicappedModel();
            }
            Handicapped handicapped = await _handicappedRepository.FindOneAsync(x => x.HandicappedId == handicappedId);
            if (handicapped == null)
            {
                throw new InfinityNotFoundException("Handicapped Data Not Found!");
            }
            HandicappedModel model = ObjectConverter<Handicapped, HandicappedModel>.Convert(handicapped);
            return model;
        }

        public async Task<HandicappedModel> SaveHandicapped(int handicappedId, HandicappedModel model)
        {
            bool isExist = await _handicappedRepository.ExistsAsync(x => (x.HandicappedCode == model.HandicappedCode || x.Name == model.Name) && x.HandicappedId != model.HandicappedId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Handicapped type data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Handicapped Data Missing!");
            }
            Handicapped handicapped = ObjectConverter<HandicappedModel, Handicapped>.Convert(model);
            if (handicappedId > 0)
            {
                handicapped = await _handicappedRepository.FindOneAsync(x => x.HandicappedId == handicappedId);
                if (handicapped == null)
                {
                    throw new InfinityNotFoundException("Handicapped Data Not Found!");
                }
                handicapped.ModifiedBy = model.ModifiedBy;
                handicapped.ModifiedDate = DateTime.Now;
            }
            else
            {
                handicapped.CreatedBy = model.CreatedBy;
                handicapped.CreatedDate = DateTime.Now;
                handicapped.IsActive = true;

            }
            handicapped.HandicappedCode = model.HandicappedCode;
            handicapped.Name = model.Name;
            handicapped.Description = model.Description;
            appCache.Remove(DataCashe.Handicapped_Get_Handicapped_Select_Model);
            await _handicappedRepository.SaveAsync(handicapped);
            model.HandicappedId = handicapped.HandicappedId;
            return model;
        }

        public async Task<bool> DeleteHandicapped(int handicappedId)
        {
            if (handicappedId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Handicapped handicapped = await _handicappedRepository.FindOneAsync(x => x.HandicappedId == handicappedId);
            if (handicapped == null)
            {
                throw new InfinityNotFoundException("Handicapped Data Not Found");
            }
            else
            {
                appCache.Remove(DataCashe.Handicapped_Get_Handicapped_Select_Model);
                return await _handicappedRepository.DeleteAsync(handicapped);
            }
        }

        public async Task<List<SelectModel>> GetHandicappedSelectModels()
        {
            List<Handicapped> handicappeds = await appCache.GetOrAddAsync(DataCashe.Handicapped_Get_Handicapped_Select_Model, () => _handicappedRepository.Where(x => x.IsActive).ToListAsync());

            return handicappeds.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.HandicappedCode),
                Value = x.HandicappedId
            }).ToList();
        }
    }
}
