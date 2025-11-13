
using Infinity.Ers.IdentityServer.Models;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Infinity.Ers.IdentityServer.Data
{
    public class UserStore : UserStore<User, Role, string, IdentityUserLogin, IdentityUserRole, IdentityUserClaim>
    {
        public UserStore(InfinityIdentityDbContext context)
            : base(context)
        {
        }
    }
}