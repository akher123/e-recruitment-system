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
    public class CountryService : ICountryService
    {
        private readonly IErsBaseRepository<Country> _countryBaseRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public CountryService(IErsBaseRepository<Country> countryBaseRepository)
        {
            _countryBaseRepository = countryBaseRepository;
            appCache = new CachingService();
        }

        public List<CountryModel> GetCountrys(int pageSize, int pageNumber, string queryText, out int total)
        {
            
            IQueryable<Country> countrys = _countryBaseRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(queryText))
                || string.IsNullOrEmpty(queryText)
                || x.CountryCode.Contains(queryText)
                || string.IsNullOrEmpty(queryText)));
            total = countrys.Count();
            countrys = countrys.OrderBy(x => x.CountryCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<CountryModel> models = ObjectConverter<Country, CountryModel>.ConvertList(countrys.ToList()).ToList();
            return models;
        }

        public async Task<CountryModel> GetCountry(int countryId)
        {
            if (countryId == 0)
            {
                return new CountryModel();
            }
            Country country = await _countryBaseRepository.FindOneAsync(x => x.CountryId == countryId);
            if (country == null)
            {
                throw new InfinityNotFoundException("Country not found");
            }
            CountryModel model = ObjectConverter<Country, CountryModel>.Convert(country);
            return model;
        }

        public async Task<CountryModel> SaveCountry(int countryId, CountryModel model)
        {
            bool isExist = await _countryBaseRepository.ExistsAsync(x => (x.CountryCode == model.CountryCode || x.Name == model.Name) && x.CountryId != model.CountryId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Country data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Country data missing");
            }
            Country country = ObjectConverter<CountryModel, Country>.Convert(model);
            if (countryId > 0)
            {
                country = await _countryBaseRepository.FindOneAsync(x => x.CountryId == countryId);
                if (country == null)
                {
                    throw new InfinityNotFoundException("Country not found !");
                }
            }
            else
            {
                country.CreatedDate = DateTime.Now;
                country.CreatedBy = model.CreatedBy;
                country.IsActive = true;
            }
            country.CountryCode = model.CountryCode;
            country.Name = model.Name;
            appCache.Remove(DataCashe.Country_Get_Country_Select_Models);
            await _countryBaseRepository.SaveAsync(country);
            actionLogService.SaveActionLog(country);
            model.CountryId = country.CountryId;
            return model;
        }
        public async Task<bool> DeleteCountry(int countryId)
        {

            if (countryId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Country country = await _countryBaseRepository.FindOneAsync(x => x.CountryId == countryId);
            if (country == null)
            {
                throw new InfinityNotFoundException("Country not found");
            }
            else
            {
                appCache.Remove(DataCashe.Country_Get_Country_Select_Models);
                return await _countryBaseRepository.DeleteAsync(country);
            }
        }


        public async Task<List<SelectModel>> GetCountrySelectModels()
        {
            List<Country> countrys = await appCache.GetOrAddAsync(DataCashe.Country_Get_Country_Select_Models, ()=> _countryBaseRepository.Where(x => x.IsActive).OrderBy(x => x.CountryCode).ToListAsync());
            List<SelectModel> selectModels = countrys.ToList().Select(x => new SelectModel()
            {
                Text = x.Name + " [" + x.CountryCode + "]",
                Value = x.CountryId
            }).ToList();

            return selectModels;
        }


}
}
