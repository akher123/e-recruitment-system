

using Infinity.Ers.IdentityServer.Models;

namespace Infinity.Ers.IdentityServer.Data
{
    public class RoleManager : Microsoft.AspNet.Identity.RoleManager<Role>
    {
        public RoleManager(RoleStore roleRepository)
            : base(roleRepository)
        {
        }
    }
}