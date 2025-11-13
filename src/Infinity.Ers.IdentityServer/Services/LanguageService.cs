using System.Collections.Generic;
using System.Linq;
using Infinity.Ers.IdentityServer.Data;

namespace Infinity.Ers.IdentityServer.Services
{ 
    public class LanguageService : ILanguageService
    {
        private readonly ILanguageRepository languageRepository;
        public LanguageService(ILanguageRepository languageRepository)
        {
            this.languageRepository = languageRepository;
        }


        public List<SelectModel> GetLanguages()
        {
            return languageRepository.All().Select(x=> new SelectModel { Value = x.CultureCode, Text= x.DisplayName}).ToList();
        }
    }
}
