using Infinity.Ers.Configuration.Data;
using Infinity.Ers.Configuration.Models;
using Infinity.Ers.ExceptionHelper;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace Infinity.Ers.Api.Providers
{
    public class ApiConfigFactory : IConfigurationFactory
    {
        public CompanyConfiguration Get()
        {
            CompanyConfiguration config = null;
            if (HttpContext.Current != null)
            {
                config = HttpContext.Current.Items["Configuration"] as CompanyConfiguration;
                if (config == null)
                {
                    config = new CompanyConfiguration();
                }
                ClaimsIdentity identity = HttpContext.Current.User.Identity as ClaimsIdentity;
                if (identity != null && identity.IsAuthenticated)
                {
                    Claim userNameClaim = identity.Claims.FirstOrDefault(x => x.Type == "preferred_username");
                    Claim userIdClaim = identity.Claims.FirstOrDefault(x => x.Type == "sub");
                    string userId = userIdClaim != null ? userIdClaim.Value : null;
                    string userName= userNameClaim != null ? userNameClaim.Value : null;
                    Claim[] roleClaims = identity.Claims.Where(x => x.Type == "role").ToArray();
                    Claim[] roleIdClaims = identity.Claims.Where(x => x.Type == "role_id").ToArray();

                    string[] userRoles = null;
                    if (!string.IsNullOrWhiteSpace(userId) && roleClaims != null && roleClaims.Any())
                    {
                        userRoles = roleClaims.Select(x => x.Value.Trim()).ToArray();
                    }
                    string[] roleIds = null;
                    if (!string.IsNullOrWhiteSpace(userId) && roleIdClaims != null && roleIdClaims.Any())
                    {
                        roleIds = roleIdClaims.Select(x => x.Value.Trim()).ToArray();
                    }
                    config.LoggedInUser = new LoggedInUser(userId, userName, roleIds, userRoles);
                }
                var request = HttpContext.Current.Request;
                string httpMethod = "";
                if (request != null)
                {
                    
                    httpMethod = request.HttpMethod;
                    string browser = "";
                    string browserVerssion = "";
                    if(request.Browser!=null)
                    {
                        browser = request.Browser.Browser;
                        browserVerssion=request.Browser.Version;
                    }
                    string actionName = "";
                    string ipAddress = "";
                    if (request.Url != null)
                    {
                        actionName = request.Url.LocalPath;
                        ipAddress =request.UserHostAddress;
                    }
                    var userAgent= HttpContext.Current.Request.UserAgent;
                    string controller = "";
                    if (userAgent!=null)
                    {
                        controller = userAgent;
                    }
                    config.HttpRequiest = new HttpRequiest(actionName, controller, httpMethod,ipAddress, browser, browserVerssion);
                }
            

            }
            else
            {
                config = System.Threading.Thread.GetData(System.Threading.Thread.GetNamedDataSlot("Configuration")) as CompanyConfiguration;
            }

            if (config == null)
            {
                throw new InfinityInternalServerException("Unabled to retrieve configuration for current operation");
            }
            return config;
        }
    }
}