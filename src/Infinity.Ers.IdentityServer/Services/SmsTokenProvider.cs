using Microsoft.AspNet.Identity;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Services
{
    public class Sms : PhoneNumberTokenProvider<User, string>
    {
        public override Task<bool> ValidateAsync(string purpose, string token, UserManager<User, string> manager, User user)
        {
            // just hard coding to validate any 2fa token
            //return Task.FromResult(true);
            return base.ValidateAsync(purpose, token, manager, user);
        }
    }
}