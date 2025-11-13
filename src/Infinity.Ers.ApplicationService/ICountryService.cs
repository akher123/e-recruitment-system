using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ICountryService
    {
        List<CountryModel> GetCountrys(int pageSize, int pageNumber, string queryText, out int total);
        Task<CountryModel> GetCountry(int countryId);
        Task<CountryModel> SaveCountry(int countryId, CountryModel model);
        Task<bool> DeleteCountry(int countryId);
        Task<List<SelectModel>> GetCountrySelectModels();
    }
}
