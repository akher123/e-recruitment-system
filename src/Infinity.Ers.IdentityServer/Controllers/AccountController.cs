using Infinity.Ers.Api.Core;
using Infinity.Ers.IdentityServer.Models;
using Infinity.Ers.IdentityServer.Services;
using System;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.IdentityServer.Controllers
{

    [RoutePrefix(IdentityRoutePrefix.Accounts)]
    [EnableCors("*", "*", "*")]
    public class AccountController : BaseController
    {
        private readonly IUserService userService;
        public AccountController(IUserService userService)
        {
            this.userService = userService;
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("get-register")]
        public IHttpActionResult GetRegister()
        {
            return Ok(new ResponseMessage<UserModel>
            {
                Result = new UserModel()
            });
        }
        [HttpPost]
        [AllowAnonymous]
        [ModelValidation]
        [Route("save-register")]
        public IHttpActionResult SaveRegister([FromBody] UserModel model)
        {
            UserModel user = new UserModel {Password = model.Password, Email = model.Email ,FirstName=model.FirstName,LastName=model.LastName};
            //userService.SaveApplicantUser(user);
            return Ok(new ResponseMessage<UserModel>
            {
                Result = model
            });
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("get-add-phone-number")]
        public IHttpActionResult AddPhoneNumber()
        {
            return Ok(new ResponseMessage<AddPhoneNumberViewModel>
            {
                Result = new AddPhoneNumberViewModel(),
            });
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("save-phone-number")]
        public IHttpActionResult AddPhoneNumber([FromBody] AddPhoneNumberViewModel model)
        {
            return Ok(new ResponseMessage<AddPhoneNumberViewModel>
            {
                Result = new AddPhoneNumberViewModel(),
            });
        }


     

    }
}