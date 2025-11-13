
using Infinity.Ers.IdentityServer.Services;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Data
{
    public class UserManager : UserManager<User, string>
    {
        public UserManager(UserStore userRepository)
            : base(userRepository)
        {

            this.PasswordValidator = new Providers.CustomPasswordValidator(6);

            this.RegisterTwoFactorProvider("sms", new Sms()
            {
                MessageFormat = "Your security code is: {0}"
            });
            this.RegisterTwoFactorProvider("email", new EmailTokenProvider()
            {
                Subject = "SecurityCode",
                BodyFormat = "Your security code is {0}"
            });
            this.SmsService = new SmsService();
            this.EmailService = new EmailService();
            var provider = new Microsoft.Owin.Security.DataProtection.DpapiDataProtectionProvider("Infinity.Ers");
            UserManager<User> userManager = new UserManager<User>(new UserStore<User>());
            this.UserTokenProvider = new Microsoft.AspNet.Identity.Owin.DataProtectorTokenProvider<User>(provider.Create("EmailConfirmation"));

        }

        public TotpSecurityStampBasedTokenProvider<User, string> SmsResetTokenProvider = new TotpSecurityStampBasedTokenProvider<User, string>();

        public async Task<IdentityResult> UpdateTokenPassword(IUserPasswordStore<User, string> passwordStore, User user, string newPassword)
        {
            return await base.UpdatePassword(passwordStore, user, newPassword);
        }
    }
}