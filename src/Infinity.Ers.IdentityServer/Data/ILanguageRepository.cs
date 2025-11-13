using Infinity.Ers.IdentityServer.Models;
using System.Collections.Generic;


namespace Infinity.Ers.IdentityServer.Data
{
    public interface ILanguageRepository
    {
        List<Language> All();
    }
}
