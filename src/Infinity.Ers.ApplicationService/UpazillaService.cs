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
    public class UpazillaService : IUpazillaService
    {
        private readonly IErsBaseRepository<Upazilla> _upazillaRepository;
        private readonly IActionLogService actionLogService;
        public UpazillaService(IActionLogService actionLogService,IErsBaseRepository<Upazilla> upazillaRepository)
        {
            this._upazillaRepository = upazillaRepository;
            this.actionLogService = actionLogService;
        }
        public List<UpazillaModel> GetUpazillas(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Upazilla> queryable = _upazillaRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText)
                || String.IsNullOrEmpty(searchText))
                || (x.District.Name.Contains(searchText)
                || String.IsNullOrEmpty(searchText))), "District.Divission");
            total = queryable.Count();
            queryable = queryable.OrderBy(x => x.District.DistrictCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<UpazillaModel> models = ObjectConverter<Upazilla, UpazillaModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }
        public async Task<UpazillaModel> GetUpazilla(int upazillaId)
        {
            if (upazillaId <= 0)
            {
                return new UpazillaModel();
            }
            Upazilla upazilla = await _upazillaRepository.FindOneAsync(x => x.UpazillaId == upazillaId, new List<string>() { "District" });
            if (upazilla == null)
            {
                throw new InfinityNotFoundException("Upazilla not found");
            }
            UpazillaModel model = ObjectConverter<Upazilla, UpazillaModel>.Convert(upazilla);
            return model;
        }

        public async Task<UpazillaModel> SaveUpazilla(int upazillaId, UpazillaModel model)
        {
            Upazilla up = await _upazillaRepository.FindOneAsync(x => x.UpazillaId == upazillaId);
            if (up != null)
            {
                if ((up.UpazillaCode == model.UpazillaCode || up.Name == model.Name) && up.UpazillaId != model.UpazillaId && up.DistrictId != model.DistrictId)
                {
                    throw new InfinityInvalidDataException("Upazila data already exist !");
                }
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Upazilla data missing");
            }
            Upazilla upazilla = ObjectConverter<UpazillaModel, Upazilla>.Convert(model);

            if (upazillaId > 0)
            {
                upazilla = await _upazillaRepository.FindOneAsync(x => x.UpazillaId == upazillaId);
                if (upazilla == null)
                {
                    throw new InfinityNotFoundException("Upazilla not found !");
                }
                upazilla.ModifiedDate = DateTime.Now;
                upazilla.ModifedBy = model.ModifedBy;
            }
            else
            {
                upazilla.CreatedDate = DateTime.Now;
                upazilla.CreatedBy = model.CreatedBy;
                upazilla.IsActive = true;
            }
            upazilla.UpazillaCode = model.UpazillaCode;
            upazilla.Name = model.Name;
            upazilla.Description = model.Description;
            upazilla.DistrictId = model.DistrictId;
            await _upazillaRepository.SaveAsync(upazilla);
            actionLogService.SaveActionLog(upazilla);
            model.UpazillaId = upazilla.UpazillaId;
            return model;
        }

        public async Task<bool> DeleteUpazilla(int upazillaId)
        {

            if (upazillaId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Upazilla upazilla = await _upazillaRepository.FindOneAsync(x => x.UpazillaId == upazillaId);
            if (upazilla == null)
            {
                throw new InfinityNotFoundException("Upazilla not found");
            }
            else
            {

                return await _upazillaRepository.DeleteAsync(upazilla);
            }
        }

        public async Task<List<CodeSelectModel>> GetUpazilaSelectModelByDistrict(int districtId)
        {
            IQueryable<Upazilla> queryable = _upazillaRepository.Where(x => x.IsActive && x.DistrictId == districtId).OrderBy(x => x.Name);

            List<Upazilla> upazillaList = await queryable.ToListAsync();
            List<CodeSelectModel> models = upazillaList.Select(x => new CodeSelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.UpazillaCode),
                Value = x.UpazillaId,
                Code = x.UpazillaCode
            }).ToList();
            return models;
        }

     
    }
}
