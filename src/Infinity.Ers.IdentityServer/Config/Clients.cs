using System.Collections.Generic;
using IdentityServer3.Core;
using IdentityServer3.Core.Models;

namespace Infinity.Ers.IdentityServer.Config
{
    public class Clients
    {
        static int identityTokenLifetime = 360000;
        static int accessTokenLifetime = 360000;
        static bool requireConsent = false;

        public static List<Client> Get()
        {
            //identityTokenLifetime = Convert.ToInt32(ConfigurationManager.AppSettings["IdentityTokenLifetime"]);
            //accessTokenLifetime = Convert.ToInt32(ConfigurationManager.AppSettings["AccessTokenLifetime"]);
            //requireConsent = Convert.ToBoolean(ConfigurationManager.AppSettings["RequireConsent"]);

            return new List<Client>
            {
                new Client
                {
                    ClientId = "infinity-ers-api-client",
                    ClientName = "Bangladesh public service commission admin client",
                    Flow = Flows.Implicit,
                    IdentityTokenLifetime =identityTokenLifetime,
                    AccessTokenLifetime = accessTokenLifetime,
                    RequireConsent = requireConsent,
                    AccessTokenType = AccessTokenType.Jwt,
                    AbsoluteRefreshTokenLifetime = accessTokenLifetime,
                    SlidingRefreshTokenLifetime = accessTokenLifetime,
                    RefreshTokenUsage = TokenUsage.OneTimeOnly,
                    RefreshTokenExpiration = TokenExpiration.Sliding,

                    // redirect = URI of the Angular application
                    RedirectUris = new List<string>
                    {
                        "http://114.134.95.236:24123/callback.html",
                        // for silent refresh
                        "http://114.134.95.236:24123/silent-renew.html",
                    },
                    PostLogoutRedirectUris = new List<string>()
                    {
                        "http://114.134.95.236:24123/index.html",
                    },

                    //  RedirectUris = new List<string>
                    //{
                    //    "http://103.48.16.114:8081/callback.html",
                    //    // for silent refresh
                    //    "http://103.48.16.114:8081/silent-renew.html",
                    //},
                    //PostLogoutRedirectUris = new List<string>()
                    //{
                    //    "http://103.48.16.114:8081/index.html",
                    //},
                    AllowedScopes = new List<string> {
                        Constants.StandardScopes.OpenId,
                        Constants.StandardScopes.Profile,
                        Constants.StandardScopes.Address,
                        Constants.StandardScopes.Email,
                        Constants.StandardScopes.Roles,
                        Constants.StandardScopes.OfflineAccess,
                        Constants.StandardScopes.AllClaims,
                        "infinity-ers-api-scope",
                        "infinity-ers-identity-api-scope"
                    },
                    AllowAccessToAllScopes = true

                },
                 new Client
                {
                    ClientId = "applicant-ers-api-client",
                    ClientName = "Bangladesh public service commission applicant client",
                    Flow = Flows.Implicit,
                    IdentityTokenLifetime =identityTokenLifetime,
                    AccessTokenLifetime = accessTokenLifetime,
                    RequireConsent = requireConsent,
                    AccessTokenType = AccessTokenType.Jwt,
                    AbsoluteRefreshTokenLifetime = accessTokenLifetime,
                    SlidingRefreshTokenLifetime = accessTokenLifetime,
                    RefreshTokenUsage = TokenUsage.OneTimeOnly,
                    RefreshTokenExpiration = TokenExpiration.Sliding,
                    // redirect = URI of the Angular application

                        RedirectUris = new List<string>
                    {
                        "http://114.134.95.236:24127/callback.html",
                        // for silent refresh
                        "http://114.134.95.236:24127/silent-renew.html",
                    },
                    PostLogoutRedirectUris = new List<string>()
                    {
                        "http://114.134.95.236:24234/index.html",
                    },

                    //RedirectUris = new List<string>
                    //{
                    //    "http://103.48.16.114:8082/callback.html",
                    //    // for silent refresh
                    //    "http://103.48.16.114:8082/silent-renew.html",
                    //},
                    //PostLogoutRedirectUris = new List<string>()
                    //{
                    //    "http://103.48.16.114:8086/index.html",
                    //},
                    AllowedScopes = new List<string> {
                        Constants.StandardScopes.OpenId,
                        Constants.StandardScopes.Profile,
                        Constants.StandardScopes.Address,
                        Constants.StandardScopes.Email,
                        Constants.StandardScopes.Roles,
                        Constants.StandardScopes.OfflineAccess,
                        Constants.StandardScopes.AllClaims,
                        "applicant-ers-api-scope",
                        "infinity-ers-identity-api-scope"
                    },
                    AllowAccessToAllScopes = true

                },
          
                 // Mobile Application Client
                new Client
                {
                    ClientName = "Bangladesh public service commission mobile applicant client",
                    ClientId = "applicant-mobile-ers-api-client",
                    Enabled = true,
                    AccessTokenType = AccessTokenType.Reference,
                    IdentityTokenLifetime =identityTokenLifetime,
                    AccessTokenLifetime = accessTokenLifetime,
                    RequireConsent = requireConsent,
                    Flow = Flows.ResourceOwner,

                    ClientSecrets = new List<Secret>
                    {
                        new Secret("21B5F798-BE55-42BC-8AA8-0025B903DC3B".Sha256())
                    },
                        AllowedScopes = new List<string> {
                        Constants.StandardScopes.OpenId,
                        Constants.StandardScopes.Profile,
                        Constants.StandardScopes.Address,
                        Constants.StandardScopes.Email,
                        Constants.StandardScopes.Roles,
                        Constants.StandardScopes.OfflineAccess,
                        Constants.StandardScopes.AllClaims,
                       "applicant-mobile-ers-api-scope",
                        "infinity-ers-identity-api-scope"

                    },

                    AllowAccessToAllScopes = true
                }
            };
        }
    }
}