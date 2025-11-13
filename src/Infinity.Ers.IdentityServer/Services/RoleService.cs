using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.IdentityServer.Data;
using Infinity.Ers.IdentityServer.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infinity.Ers.Configuration.ServiceModel;

namespace Infinity.Ers.IdentityServer.Services
{
    public class RoleService : RoleManager<Role>, IRoleService
    {
       
        private readonly RoleStore _roleStore;

        public RoleService(RoleStore roleStore) : base(roleStore)
        {
            this._roleStore = roleStore;
        }

        public bool IsRoleExist(string name)
        {
            return base.RoleExistsAsync(name).Result;
        }

        public  List<Role> GetRoles()
        {
            return base.Roles.ToList();
        }

        public List<RoleModel> GetRoles(UserModel user)
        {
            List<Role> roles;

            if (string.IsNullOrWhiteSpace(user.CompanyId))
            {
                roles = _roleStore.Roles.ToList();
            }
            else
            {
                roles = _roleStore.Roles.Where(x => x.CompanyId == user.CompanyId).ToList();
            }

            return roles.Select(x => new RoleModel
            {
                Id = x.Id,
                Name = x.Name,
                TotalUser = x.Users.Count
            }).ToList();
        }

        public Role GetRole(string roleId)
        {
            if (String.IsNullOrWhiteSpace(roleId))
            {
                return new Role();
            }
            Role role = _roleStore.Roles.FirstOrDefault(p => p.Id == roleId);
            if (role == null)
            {
                throw new InfinityNotFoundException("Role not found !");
            }
            return role;
        }

        public async Task<Role> Save(string roleId, Role model)
        {
            if (String.IsNullOrWhiteSpace(roleId))
            {
                var role = _roleStore.Roles.SingleOrDefault(x => x.Id == roleId);

                if (role == null)
                {
                    throw new InfinityNotFoundException("Role not found !");
                }
                role.CompanyId = model.CompanyId;
                role.Name = model.Name;
                await _roleStore.UpdateAsync(role);
            }

            else
            {
                await _roleStore.CreateAsync(model);
            }

            return model;
        }

        public async Task<int>  Delete(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                throw new InfinityArgumentMissingException("Invalid Role !");
            }

            Models.Role role = _roleStore.Roles.SingleOrDefault(x => x.Id == roleId);

            if (role == null)
            {
                throw new InfinityNotFoundException("roles.html");
            }
        
           await _roleStore.DeleteAsync(role);

            return 1;
        }

        public List<Role> GetRoles(string companyId)
        {
            return base.Roles.Where(x => x.CompanyId == companyId).ToList();
        }


    
    }
}