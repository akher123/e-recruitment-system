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
   public class DistrictService: IDistrictService
    {
        private readonly IErsBaseRepository<District> _districtRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public DistrictService(IActionLogService actionLogService,IErsBaseRepository<District> districtRepository)
        {
            _districtRepository = districtRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }

        public List<DistrictModel> GetDistricts(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<District> districts = _districtRepository
                .FilterWithInclude(x =>  x.IsActive 
                && ((x.Name.Contains(searchText) 
                || String.IsNullOrEmpty(searchText)) 
                || (x.Divission.Name.Contains(searchText) 
                || String.IsNullOrEmpty(searchText))), "Divission");
            total = districts.Count();
            districts = districts.OrderBy(x => x.DistrictCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<DistrictModel> models = ObjectConverter<District, DistrictModel>.ConvertList(districts.ToList()).ToList();
            return models;
        }
        public async Task<DistrictModel> GetDistrict(int districtId)
        {
            if (districtId == 0)
            {
                return new DistrictModel();
            }
            District district = await _districtRepository.FindOneAsync(x => x.DistrictId == districtId);
            if (district == null)
            {
                throw new InfinityNotFoundException("District not found");
            }
            DistrictModel model = ObjectConverter<District, DistrictModel>.Convert(district);
            return model;
        }

        public async Task<DistrictModel> SaveDistrict(int districtId, DistrictModel model)
        {
            bool isExist = await _districtRepository.ExistsAsync(x => (x.DistrictCode == model.DistrictCode || x.Name == model.Name) && x.DistrictId != model.DistrictId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("District data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("District data missing");
            }
            District district = ObjectConverter<DistrictModel, District>.Convert(model);
            if (districtId > 0)
            {
                district = await _districtRepository.FindOneAsync(x => x.DistrictId == districtId);
                if (district == null)
                {
                    throw new InfinityNotFoundException("District not found !");
                }
                district.ModifiedBDate = DateTime.Now;
                district.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                district.CreatedDate = DateTime.Now;
                district.CreatedBy = model.CreatedBy;
                district.IsActive = true;
            }
            district.DistrictCode = model.DistrictCode;
            district.Name = model.Name;
            district.DivissionId = model.DivissionId;
            await _districtRepository.SaveAsync(district);
            actionLogService.SaveActionLog(district);
            appCache.Remove(DataCashe.District_Get_District_Select_Model);
            model.DistrictId = district.DistrictId;
            return model;
        }

        public async Task<bool> DeleteDistrict(int districtId)
        {

            if (districtId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            District district = await _districtRepository.FindOneAsync(x => x.DistrictId == districtId);
            if (district == null)
            {
                
                throw new InfinityNotFoundException("District not found");
            }
            else
            {
                appCache.Remove(DataCashe.District_Get_District_Select_Model);
                return await _districtRepository.DeleteAsync(district);
            }
        }

        public async Task<List<SelectModel>> GetDistrictSelectModelByDivission(int divissionId)
        {
            string divisionCode = divissionId.ToString();
            List<District> districts = await  _districtRepository.Where(x => x.IsActive&&x.Divission.DivissionCode== divisionCode).OrderBy(x => x.DistrictCode).ToListAsync();
            List<SelectModel> selectModels =  districts.Select(x => new SelectModel()
            {
                Text =x.Name +" ["+ x.DistrictCode + "] ",
                Value = x.DistrictId
            }).ToList();

            return selectModels;
        }

        public async Task<List<SelectModel>>  GetDistrictSelectModel()
        {
            List<District> districts = await appCache.GetOrAddAsync(DataCashe.District_Get_District_Select_Model, ()=> _districtRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync());
            List<SelectModel> selectModels = districts.Select(x => new SelectModel()
            {
                Text = x.Name + " [" + x.DistrictCode + "] ",
                Value = x.DistrictId
            }).ToList();

            return selectModels;
        }
    }
}
