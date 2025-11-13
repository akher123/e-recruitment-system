using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin;
using Owin;
using System.Security.Cryptography.X509Certificates;
using IdentityServer3.AccessTokenValidation;
using System.IdentityModel.Tokens;

[assembly: OwinStartup(typeof(Infinity.Ers.Api.Startup))]

namespace Infinity.Ers.Api
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            JwtSecurityTokenHandler.InboundClaimTypeMap = new Dictionary<string, string>();
         
            app.UseIdentityServerBearerTokenAuthentication(
                new IdentityServerBearerTokenAuthenticationOptions
                {
                    Authority = PortalConfig.Authority,
                    RequiredScopes = new[] { "infinity-ers-api-scope", "applicant-ers-api-scope", "applicant-mobile-ers-api-scope" },
                    ValidationMode = ValidationMode.ValidationEndpoint,
                    //DelayLoadMetadata = true,
                });

            ConfigureAuth(app);
        }

        private X509Certificate2 LoadCertificate()
        {
            return new X509Certificate2(
                string.Format(@"{0}\certificates\idsrv3test.pfx",
                    AppDomain.CurrentDomain.BaseDirectory), "idsrv3test");
        }
    }
}
