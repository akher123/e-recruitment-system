using Infinity.Ers.IdentityServer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Infinity.Ers.IdentityServer.Models;
using Microsoft.AspNet.Identity;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [RoutePrefix("core/authentication")]
    public class AuthenticationController : Controller
    {
        UserManager userManager;
        UserStore userStore;
        public AuthenticationController()
        {
            userStore = new UserStore(new InfinityIdentityDbContext("Administration"));
            userManager = new UserManager(userStore);
        }
        [Route("forget-password")]
        [AllowAnonymous]
        [HttpGet]
        public ActionResult ForgetPassword()
        {
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("forget-password")]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user == null || !(await userManager.IsEmailConfirmedAsync(user.Id)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return View("ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                string code = await userManager.GeneratePasswordResetTokenAsync(user.Id);
                var callbackUrl = Url.Action("reset-password", "core/authentication", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                await userManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                return RedirectToAction("forgot-password-confirmation", "core/authentication");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [Route("forgot-password-confirmation")]
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPassword
        [AllowAnonymous]
        [Route("reset-password")]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("reset-password")]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("reset-password-unable", "core/authentication");
            }
            var result = await userManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("reset-password-confirmation", "core/authentication");
            }
            
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        [Route("reset-password-confirmation")]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        [Route("reset-password-unable")]
        public ActionResult ResetPasswordUnable()
        {
            return View();
        }

        [Route("reset-password-sms")]
        [AllowAnonymous]
        [HttpGet]
        public ActionResult ResetPasswordSms()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("reset-password-sms")]
        public async Task<ActionResult> ResetPasswordSms(string phoneNumber)
        {
            var user = userManager.Users.FirstOrDefault(x=>x.PhoneNumber == phoneNumber && x.PhoneNumberConfirmed );
            if (user == null)
            {
                ViewBag.Message = "Invalid Phonenumber.!!";
                return View(new ResetPasswordSmsViewModel());
            }
            var token = await userManager.SmsResetTokenProvider.GenerateAsync("Reset Password", this.userManager, user);
            var message = "Your security code is " + token;
            await userManager.SendSmsAsync(user.Id, message);

            return RedirectToAction("reset-password-confirmation-sms", "core/authentication");
        }

        [Route("reset-password-confirmation-sms")]
        [AllowAnonymous]
        [HttpGet]
        public ActionResult ResetPasswordConfirmationSms()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("reset-password-confirmation-sms")]
        public async Task<ActionResult> ResetPasswordConfirmationSms(ResetPasswordSmsViewModel model)
        {
            var user = userManager.Users.FirstOrDefault(x => x.PhoneNumber == model.PhoneNumber && x.PhoneNumberConfirmed);
            if (user == null)
            {
                ViewBag.Message = "Invalid Phonenumber.!!";
                return View(model);
            }
            var valid = await userManager.SmsResetTokenProvider.ValidateAsync("Reset Password", model.Code, this.userManager, user);
            if (valid)
            {
                IUserPasswordStore<User, string> passwordStore = userStore as IUserPasswordStore<User, string>;

                var result = await userManager.UpdateTokenPassword(passwordStore, user, model.Password);
                if (result.Succeeded)
                {
                    var res = await userManager.UpdateAsync(user);

                    if (res.Succeeded)
                    {
                        return RedirectToAction("reset-password-confirmation", "core/authentication");
                    }
                        
                }
            }

            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("verify-phone-number")]
        public async Task<ActionResult> VerifyPhoneNumber()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("verify-phone-number")]
        public async Task<ActionResult> VerifyPhoneNumber(VerifyPhoneNumberViewModel model)
        {
            var user = userManager.Users.FirstOrDefault(x => x.PhoneNumber == model.PhoneNumber && !x.PhoneNumberConfirmed);
            if (user == null)
            {
                ViewBag.Message = "Invalid Phonenumber.!!";
                return View(model);
            }
            var result = await userManager.ChangePhoneNumberAsync(user.Id, model.PhoneNumber, model.Code);

            if (!result.Succeeded)
            {
                ViewBag.Message = "Invalid Code.!!";
                return View(model);
            }
            // Send an email with this link
            string code = await userManager.GenerateEmailConfirmationTokenAsync(user.Id);
            var callbackUrl = Url.Action("verify-email-address", "core/authentication", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
            await userManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

            return RedirectToAction("Confirm-email", "core/authentication");
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Confirm-email")]
        public ActionResult ConfirmEmail()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("verify-email-address")]
        public async Task<ActionResult> VarifyEmailAddress(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var result = await userManager.ConfirmEmailAsync(userId, code);
            if (result.Succeeded)
            {
                if (IdentityConfig.IsEnableRegFee)
                {
                    return RedirectToAction("create-registration-fee", "core/registration-fee", new { userId = userId });
                }
                else
                {
                    return Redirect(IdentityConfig.ApplicantUri);
                }

            }
            return View("Error");
        }


        [HttpGet]
        [AllowAnonymous]
        [Route("login")]
        public ActionResult Login()
        {
            return Redirect(IdentityConfig.ApplicantUri);
        }
     
    }
}