using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.General.Api
{
    public static class GeneralRoutePrefix
    {
        private const string GeneralRoutePrefixBase = ApiRoutePrefix.RoutePrefixBase + "general/";
        public const string PublicHomePage = GeneralRoutePrefixBase + "general-home";
    }
}
