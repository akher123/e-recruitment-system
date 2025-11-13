

using Infinity.Ers.Api.Core;
using Infinity.Ers.IdentityServer.Services;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [RoutePrefix("core/registration-fee")]
    public class RegistrationFeeController : Controller
    {
        private readonly IUserService userService;

        public RegistrationFeeController(IUserService userService)
        {
            this.userService = userService;
        }

        [Route("create-registration-fee")]
        [AllowAnonymous]
        [HttpGet]
        public ActionResult CreateRegistrationFee(System.Guid userId)
        {
            RegistrationFeeViewModel vm = new RegistrationFeeViewModel();
            vm.UserId = userId;
            return View(vm);
        }
        [Route("save-registration-fee")]
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> SaveRegistrationFee(RegistrationFeeViewModel model)
        {
            RegistrationFeeModel regFee = new RegistrationFeeModel();
            regFee.UserId = model.UserId;
            regFee.PeriodId = model.PeriodId;
            regFee.Fees = model.Fees;
            regFee.ProviderId = model.ProviderId;
            regFee.TrxId = model.TrxId;
            regFee.PhoneNumber = model.PhoneNumber;
            var  result =await SaveRegFee(regFee);
            if (result.Result&&result.IsError==false)
            {
                var user = userService.GetUserInfo(model.UserId.ToString());
                user.IsVarified = true;
                userService.UpdateVarifiedUser(user.Id,user);
                return Redirect(IdentityConfig.ApplicantUri);
            }
            else
            {
                model.IsError = result.IsError;
                model.Message= result.Message;
                return View("CreateRegistrationFee", model);
            }
            
        }
        [Route("get-service-fee")]
        [AllowAnonymous]
        [HttpGet]
        public async Task<JsonResult> GetServiceFee(int period)
        {
            string baseUrl = PortalConfig.EductionBoradResultUri;
            var url = baseUrl + "/api/admin/service-fees/get-service-fee-period/"+ period;
            double totalFee = 0;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var customerJsonString = await response.Content.ReadAsStringAsync();
                    totalFee = JsonConvert.DeserializeObject<ResponseMessage<double>>(custome‌​rJsonString).Result;
                }
            }
            return Json(totalFee,JsonRequestBehavior.AllowGet);
        }
        [NonAction]
        private async Task<ResponseMessage<bool>> SaveRegFee(RegistrationFeeModel model)
        {
            string baseUrl = PortalConfig.EductionBoradResultUri;
            var url = baseUrl + "/api/admin/service-fees/save-registration-fee" ;
            ResponseMessage<bool> result = new ResponseMessage<bool>();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.PostAsJsonAsync(url,model).Result;
                if (response.IsSuccessStatusCode)
                {
                    var customerJsonString = await response.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<ResponseMessage<bool>>(customerJsonString);
                }
                else
                {
                    var customerJsonString = await response.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<ResponseMessage<bool>>(customerJsonString);
                }
            }
            return result;
        }

    }
}