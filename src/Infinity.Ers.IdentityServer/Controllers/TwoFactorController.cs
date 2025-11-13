using IdentityServer3.Core.Extensions;
using Infinity.Ers.IdentityServer.Data;
using Infinity.Ers.IdentityServer.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [Route("core/2fa")]
    public class TwoFactorController : Controller
    {
        UserManager userManager;

        public TwoFactorController()
        {
            userManager = new UserManager(new UserStore(new InfinityIdentityDbContext("Administration")));
        }

        public async Task<ActionResult> Index(SendCodeViewModel model)
        {
            var ctx = Request.GetOwinContext();
            var user = await ctx.Environment.GetIdentityServerPartialLoginAsync();

            var userId = user.FindFirst("sub").Value;

            var userInfo = userManager.FindByIdAsync(userId).Result;

            if (!userInfo.PhoneNumberConfirmed)
            {
                var token = userManager.GenerateChangePhoneNumberTokenAsync(userInfo.Id, userInfo.PhoneNumber).Result;
                await userManager.SendSmsAsync(userInfo.Id, token);
                return Redirect("~/core/authentication/verify-phone-number");
            }

            if (!userInfo.EmailConfirmed)
            {
                string code = await userManager.GenerateEmailConfirmationTokenAsync(userInfo.Id);
                var callbackUrl = Url.Action("verify-email-address", "core/authentication", new { userId = userInfo.Id, code = code }, protocol: Request.Url.Scheme);
                await userManager.SendEmailAsync(userInfo.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");
                return Redirect("~/core/authentication/Confirm-email");
            }

            //var smsToken = await userManager.GenerateTwoFactorTokenAsync(userId, "sms");
            //var smsIdentityResult = await userManager.NotifyTwoFactorTokenAsync(userId, "sms", smsToken);

            //var emailToken = await userManager.GenerateTwoFactorTokenAsync(userId, "email");
            //var emailIdentityResult = await userManager.NotifyTwoFactorTokenAsync(userId, "email", emailToken);

            if (user == null)
            {
                return View("Error");
            }

            //return View("Index");
            var resumeUrl = await ctx.Environment.GetPartialLoginResumeUrlAsync();
            return Redirect(resumeUrl);
        }

        [HttpPost]
        public async Task<ActionResult> Index(string code)
        {
            var ctx = Request.GetOwinContext();

            var user = await ctx.Environment.GetIdentityServerPartialLoginAsync();
            if (user == null)
            {
                return View("Error");
            }
            
            var id = user.FindFirst("sub").Value;

            var smsValidation = await this.userManager.VerifyTwoFactorTokenAsync(id, "sms", code);
            var emailValidation = await this.userManager.VerifyTwoFactorTokenAsync(id, "email", code);
            
            if (!smsValidation && !emailValidation)
            {
                ViewData["message"] = "Incorrect code";
                return View("Index");
            }

            var claims = user.Claims.Where(c => c.Type != "amr").ToList();
            claims.Add(new Claim("amr", "2fa"));
            await ctx.Environment.UpdatePartialLoginClaimsAsync(claims);

            var resumeUrl = await ctx.Environment.GetPartialLoginResumeUrlAsync();
            return Redirect(resumeUrl);
        }
    }
}