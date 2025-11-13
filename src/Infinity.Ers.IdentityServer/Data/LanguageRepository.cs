using Infinity.Ers.IdentityServer.Models;
using System.Collections.Generic;
using System.Linq;


namespace Infinity.Ers.IdentityServer.Data
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly InfinityIdentityDbContext context;
        public LanguageRepository(InfinityIdentityDbContext context)
        {
            this.context = context;
        }

        public List<Language> All()
        {
            return context.Languages.ToList();
        }
    }
}