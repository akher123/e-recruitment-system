using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.IdentityServer
{
    public class IdentityRoutePrefix
    {
        private const string IdentityRoutePrefixBase = ApiRoutePrefix.RoutePrefixBase + "Configuration/";
        public const string ActionList = IdentityRoutePrefixBase + "action-lists";
        public const string Module = IdentityRoutePrefixBase + "modules";
        public const string Feature = IdentityRoutePrefixBase + "features";
        public const string Roles = IdentityRoutePrefixBase + "roles";
        public const string Users = IdentityRoutePrefixBase + "users";
        public const string Accounts = IdentityRoutePrefixBase + "accounts";
    }
}