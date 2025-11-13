
using Infinity.Ers.IdentityServer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Services
{
    public interface IRoleService
    {
        bool IsRoleExist(string name);
        List<Role> GetRoles();
        List<RoleModel> GetRoles(UserModel user);
        List<Role> GetRoles(string companyId);
        Role GetRole(string roleId);
        Task<Role> Save(string roleId, Role model);
        Task<int> Delete(string roleId);
    }
}