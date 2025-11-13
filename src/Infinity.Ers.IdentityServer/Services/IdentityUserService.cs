using IdentityServer3.AspNetIdentity;
using IdentityServer3.Core.Models;
using IdentityServer3.Core.Services;
using Infinity.Ers.IdentityServer.Data;
using Infinity.Ers.IdentityServer.Models;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Ninject.Activation;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Policy;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Services
{
    public class IdentityUserService : AspNetIdentityUserService<User, string>
    {
        private readonly OwinEnvironmentService _owinEnvironmentService;


        public IdentityUserService(UserManager userManager, OwinEnvironmentService owinEnvironmentService) : base(userManager)
        {
            _owinEnvironmentService = owinEnvironmentService;
        }

        protected override async Task<IEnumerable<Claim>> GetClaimsFromAccount(User user)
        {
            List<Claim> claims = (await base.GetClaimsFromAccount(user)).ToList();

            if (!string.IsNullOrWhiteSpace(user.FirstName))
            {
                claims.Add(new Claim("given_name", user.FirstName));
            }
            if (!string.IsNullOrWhiteSpace(user.LastName))
            {
                claims.Add(new Claim("family_name", user.LastName));
            }
            if (!string.IsNullOrWhiteSpace(user.CultureCode))
            {
                claims.Add(new Claim("culture_code", user.CultureCode));
            }
            if (!string.IsNullOrWhiteSpace(user.Id))
            {
                claims.Add(new Claim("user_id", user.Id));
            }

            if (user.Roles.Any())
            {
                List<Claim> roleIdClaims = user.Roles.Select(x => new Claim("role_id", x.RoleId)).ToList();
                claims.AddRange(roleIdClaims);
            }
            return claims;
        }

        public override async Task AuthenticateLocalAsync(LocalAuthenticationContext ctx)
        {
            var username = ctx.UserName;
            var password = ctx.Password;
            var message = ctx.SignInMessage;

            ctx.AuthenticateResult = null;

            if (!userManager.SupportsUserPassword)
            {
                return;
            }
            var user = userManager.FindByEmail(username);

            if (user == null)
            {
                user = userManager.Users.FirstOrDefault(x => x.PhoneNumber == username);
            }

            //if (user != null && !user.IsActive)
            //{
            //    var token = userManager.GenerateChangePhoneNumberTokenAsync(user.Id, user.PhoneNumber).Result;
            //    await userManager.SendSmsAsync(user.Id, token);
            //    ctx.AuthenticateResult = new AuthenticateResult("/core/authentication/verify-phone-number");
            //    return;
            //}

            if (user != null && !user.PhoneNumberConfirmed)
            {
                var token = userManager.GenerateChangePhoneNumberTokenAsync(user.Id, user.PhoneNumber).Result;
                await userManager.SendSmsAsync(user.Id, "Your Security code is :" + token);
                ctx.AuthenticateResult = new AuthenticateResult("Phonenumber Not Confirmed");
                return;
            }

            //if (user != null && !user.EmailConfirmed)
            //{
            //    string code = await userManager.GenerateEmailConfirmationTokenAsync(user.Id);
            //    //var callbackUrl = Url.Action("verify-email-address", "core/authentication", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
            //    var callbackUrl = "http://114.134.95.236:24116/core/authentication/verify-email-address?userId=" + user.Id + "&code=" + code;
            //    await userManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");
            //    ctx.AuthenticateResult = new AuthenticateResult("email");
            //    return;
            //}


            if (user != null && user.IsActive)
            {
                if (userManager.SupportsUserLockout &&
                    await userManager.IsLockedOutAsync(user.Id))
                {
                    return;
                }

                if (await userManager.CheckPasswordAsync(user, password))
                {
                    if (userManager.SupportsUserLockout)
                    {
                        await userManager.ResetAccessFailedCountAsync(user.Id);
                    }

                    var result = await PostAuthenticateLocalAsync(user, message);
                    if (result == null)
                    {
                        var claims = await GetClaimsForAuthenticateResult(user);
                        result = new AuthenticateResult(user.Id.ToString(), await GetDisplayNameForAccountAsync(user.Id), claims);
                    }

                    ctx.AuthenticateResult = result;
                }
                else if (userManager.SupportsUserLockout)
                {
                    await userManager.AccessFailedAsync(user.Id);
                }
            }
        }
   
        protected override async Task<AuthenticateResult> PostAuthenticateLocalAsync(User user, SignInMessage message)
        {
            if (user.TwoFactorEnabled)
            {
                var owinContext = new OwinContext(_owinEnvironmentService.Environment);
                var result = await owinContext.Authentication.AuthenticateAsync(DefaultAuthenticationTypes.TwoFactorRememberBrowserCookie);
                if (result == null) return new AuthenticateResult("/core/2fa", user.Id, string.Format("{0} {1}", user.FirstName, user.LastName));
            }

            return await base.PostAuthenticateLocalAsync(user, message);
        }

    }
}