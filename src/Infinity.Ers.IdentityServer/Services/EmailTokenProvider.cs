using Microsoft.AspNet.Identity;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Services
{
    public class EmailTokenProvider : EmailTokenProvider<User, string>
    {
        public override Task<bool> ValidateAsync(string purpose, string token, UserManager<User, string> manager, User user)
        {
            return base.ValidateAsync(purpose, token, manager, user);
        }
    }
}