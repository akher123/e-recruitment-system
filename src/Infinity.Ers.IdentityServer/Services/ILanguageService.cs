using System.Collections.Generic;

namespace Infinity.Ers.IdentityServer
{
    public interface ILanguageService
    {
        List<SelectModel> GetLanguages();
    }
}
