using System.Collections.Generic;
using IdentityServer3.Core;
using IdentityServer3.Core.Models;

namespace Infinity.Ers.IdentityServer.Config
{
    public class Scopes
    {
        public static IEnumerable<Scope> Get()
        {
            return new Scope[]
            {
                StandardScopes.OpenId,
                StandardScopes.Profile,
                StandardScopes.Email,
                StandardScopes.Roles,
                StandardScopes.OfflineAccess,
                StandardScopes.AllClaims,
                new Scope
                {
                    Name = "infinity-ers-api-scope",
                    DisplayName = "BPSC",
                    Description = "Allow the application to manage infinity.",
                    Type = ScopeType.Identity,
                    Claims = new List<ScopeClaim>()
                    {
                        new ScopeClaim("role", true),
                        new ScopeClaim(Constants.ClaimTypes.Name, true),
                        new ScopeClaim(Constants.ClaimTypes.Email, true),
                        new ScopeClaim("given_name", alwaysInclude: true),
                        new ScopeClaim("family_name", alwaysInclude: true),
                        new ScopeClaim("culture_code", alwaysInclude: true),
                        new ScopeClaim("role_id", alwaysInclude: true),
                        new ScopeClaim("user_id", alwaysInclude: true)
                    },

                    IncludeAllClaimsForUser = true
                },
                    new Scope
                {
                    Name = "applicant-ers-api-scope",
                    DisplayName = "BPSC",
                    Description = "Allow the application to manage infinity.",
                    Type = ScopeType.Identity,
                    Claims = new List<ScopeClaim>()
                    {
                        new ScopeClaim("role", true),
                        new ScopeClaim(Constants.ClaimTypes.Name, true),
                        new ScopeClaim(Constants.ClaimTypes.Email, true),
                        new ScopeClaim("given_name", alwaysInclude: true),
                        new ScopeClaim("family_name", alwaysInclude: true),
                        new ScopeClaim("culture_code", alwaysInclude: true),
                        new ScopeClaim("role_id", alwaysInclude: true),
                        new ScopeClaim("user_id", alwaysInclude: true)
                    },

                    IncludeAllClaimsForUser = true
                },

                        new Scope
                {
                    Name = "applicant-mobile-ers-api-scope",
                    DisplayName = "BPSC",
                    Description = "Allow the application to manage infinity.",
                    Type = ScopeType.Resource,
                    Claims = new List<ScopeClaim>()
                    {
                        new ScopeClaim("role", true),
                        new ScopeClaim(Constants.ClaimTypes.Name, true),
                        new ScopeClaim(Constants.ClaimTypes.Email, true),
                        new ScopeClaim("given_name", alwaysInclude: true),
                        new ScopeClaim("family_name", alwaysInclude: true),
                        new ScopeClaim("culture_code", alwaysInclude: true),
                        new ScopeClaim("role_id", alwaysInclude: true),
                        new ScopeClaim("user_id", alwaysInclude: true)
                    },

                    IncludeAllClaimsForUser = true
                },
                new Scope
                {
                    Name = "infinity-ers-identity-api-scope",
                    DisplayName = "Itolk",
                    Description = "Allow the application to manage soft code erp.",
                    Type = ScopeType.Resource,
                    Claims = new List<ScopeClaim>()
                    {
                         new ScopeClaim("role", true),
                        new ScopeClaim(Constants.ClaimTypes.Name, true),
                        new ScopeClaim(Constants.ClaimTypes.Email, true),

                        new ScopeClaim("given_name", alwaysInclude: true),
                        new ScopeClaim("family_name", alwaysInclude: true),
                        new ScopeClaim("culture_code", alwaysInclude: true),
                        new ScopeClaim("role_id", alwaysInclude: true),
                        new ScopeClaim("user_id", alwaysInclude: true)
                    },

                    IncludeAllClaimsForUser = true
                },
             
            };
        }
    }
}