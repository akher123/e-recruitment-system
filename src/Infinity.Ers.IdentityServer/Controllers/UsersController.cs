

using Infinity.Ers.Api.Core;
using Infinity.Ers.IdentityServer.Models;
using Infinity.Ers.IdentityServer.Services;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [RoutePrefix(IdentityRoutePrefix.Users)]
    [EnableCors("*", "*", "*")]
    public class UsersController : BaseController
    {
        private readonly IUserService userService;
        private readonly ILanguageService _languageService;
        public UsersController(IUserService userService, ILanguageService languageService)
        {
            this.userService = userService;
            this._languageService = languageService;
        }

        [HttpGet]
        [Route("get-users")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetUsers(int ps, int pn, string q)
        {
            int total = 0;
            return Ok(new ResponseMessage<UserViewModel>
            {
                Result = new UserViewModel { Users = userService.GetUsers(ps, pn, out total), LoginUserId = base.UserId},
                Total = total
            });
        }


        [HttpGet]
        [Route("get-user")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IHttpActionResult GetUser(string userId)
        {
            return Ok(new ResponseMessage<UserViewModel>
            {
                Result = new UserViewModel
                {
                    User = userService.GetUser(userId),
                    Languages = _languageService.GetLanguages()
                }
            });
        }

        [HttpPost]
        [ModelValidation]
        [Route("save-user")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IHttpActionResult SaveUser([FromBody] UserModel model)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = userService.SaveUser(null, model)
            });
        }

        [HttpPut]
        [Route("update-user/{userId}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IHttpActionResult UpdateUser(string userId, [FromBody] UserModel model)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = userService.SaveUser(userId, model)

            });
        }

        [HttpDelete]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        [Route("delete-user/{userId}")]
        public IHttpActionResult DeleteUser(string userId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = userService.DeleteUser(userId)
            });
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        [Route("get-user-roles/{userId}")]
        public IHttpActionResult GetUserRoles(string userId)
        {
            return Ok(new ResponseMessage<UserViewModel>
            {
                Result = new UserViewModel
                {
                    User = userService.GetUser(userId),
                    UserRoles = userService.GetUserRoles(userId)
                }
            });
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        [Route("save-user-roles/{userId}")]
        public IHttpActionResult SaveUserRoles(string userId, UserRoleModel[] userRoles)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = userService.SaveUserRoles(userId, userRoles),
            });
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("get-user-board-result")]
        public IHttpActionResult GetBoardResult(string userId)
        {
            EducationBoardResult boardResult = userService.GetBoardResult(userId);
            return Ok(new ResponseMessage<EducationBoardResult>
            {
                Result = boardResult
            });
        }

    }
}
