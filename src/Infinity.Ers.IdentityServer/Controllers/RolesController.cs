
using IdentityServer3.Core.Services;
using Infinity.Ers;
using Infinity.Ers.Api.Core;
using Infinity.Ers.IdentityServer;
using Infinity.Ers.IdentityServer.Models;
using Infinity.Ers.IdentityServer.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Softcode.Erp.IdentityServer.Controllers
{
    [RoutePrefix(IdentityRoutePrefix.Roles)]
    [EnableCors("*", "*", "*")]
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;
        private readonly Infinity.Ers.Configuration.IRoleFeatureService roleFeature;
        private readonly Infinity.Ers.IdentityServer.Services.IUserService _userService;

        public RolesController(IRoleService roleService, Infinity.Ers.IdentityServer.Services.IUserService userService, Infinity.Ers.Configuration.IRoleFeatureService roleFeature)
        {
            this._roleService = roleService;
            this._userService = userService;
            this.roleFeature = roleFeature;
        }

     
        [HttpGet]
        [Route("get-roles")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IHttpActionResult GetRoles(int ps, int pn, string q)
        {
            int total = 0;
            return Ok(new ResponseMessage<List<RoleModel>>
            {
                Result = _roleService.GetRoles(_userService.GetUser(UserId)),
                Total = total
            });
        }

        [HttpGet]
        [Route("get-role")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IHttpActionResult GetRole(string roleId)
        {
            return Ok(new ResponseMessage<Role>
            {
                Result = _roleService.GetRole(roleId)
            });
        }

        [HttpPost]
        [ModelValidation]
        [Route("save-role")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IHttpActionResult> SaveRole([FromBody] Role model)
        {
            UserModel userModel = _userService.GetUser(UserId);
            model.CompanyId = userModel.CompanyId;
            return Ok(new ResponseMessage<Role>
            {
                Result = await _roleService.Save("", model)
            });
        }

        [HttpPut]
        [ModelValidation]
        [Route("update-role/{roleId}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IHttpActionResult>  UpdateRole(string roleId, [FromBody] Role model)
        {
            return Ok(new ResponseMessage<Role>
            {
                Result = await _roleService.Save(roleId, model)
            });
        }

        [HttpDelete]
        [Route("delete-role/{roleId}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IHttpActionResult> DeleteRole(string roleId)
        {
            return Ok(new ResponseMessage<int>
            {
                Result = await _roleService.Delete(roleId)
            });
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        [Route("get-role-features/{roleId}")]
        public IHttpActionResult GetRoleFeatures(string roleId)
        {
            return Ok(new ResponseMessage<RoleFeatureViewModel>
            {
                Result = new RoleFeatureViewModel
                {
                    Role = _roleService.GetRole(roleId),
                    RoleFeatures = roleFeature.GetRoleFeatures(roleId)
                }
            });
        }

        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        [Route("update-role-features/{roleId}")]
        public IHttpActionResult SaveRoleFeatures(string roleId, Infinity.Ers.Configuration.ServiceModel.RoleFeatureModel[] roleFeatures)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = roleFeature.SaveRoleFeatures(roleId, roleFeatures),
            });
        }
    }
}