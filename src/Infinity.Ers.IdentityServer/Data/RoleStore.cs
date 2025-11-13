
using Infinity.Ers.IdentityServer.Models;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Infinity.Ers.IdentityServer.Data
{
    public class RoleStore : RoleStore<Role>
    {
        public RoleStore(InfinityIdentityDbContext context)
            : base(context)
        {
        }
    }
}