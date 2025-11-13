
using Infinity.Ers.IdentityServer.Models;
using Infinity.Ers.IdentityServer.Services;
using System;
using System.Web.Mvc;
using IdentityServer3.Core;
using Infinity.Ers.IdentityServer.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.IdentityServer.Controllers
{
    public class RegistrationController : Controller
    {
        UserManager userManager;
        UserStore userStore;
        private readonly IUserService userService;
        public RegistrationController(IUserService userService)
        {
            this.userService = userService;

            userStore = new UserStore(new InfinityIdentityDbContext("Administration"));
            userManager = new UserManager(userStore);
        }

        [Route("core/localregistration")]
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Index(string signin)
        {
            ModelState.Clear();
            ViewBag.LogingUrl = HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Authority + "/core/" + Constants.RoutePaths.Login + "?signin=" + signin;
            RegisterViewModel vm = new RegisterViewModel();
            return View(vm);
        }

        [Route("core/localregistration")]
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> Index(string signin, RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                Models.ApplicantModel applicant = new Models.ApplicantModel
                {
                   Password = model.Password,
                    Email = model.Email,
                    FirstName = "Applicant User",
                    LastName = "Applicant User",
                    EducationType = model.EducationType,
                    EducationBoard = model.EducationBoard,
                    PassingYear = model.PassingYear,
                    RollNumber = model.RollNumber,
                    RegistrationNumber = model.RegistrationNumber,
                    DateOfBirth = model.DateOfBirth.GetValueOrDefault(),
                    PhoneNumber = model.PhoneNumber,
                    
                };
                EducationBoardResult boardResult = new EducationBoardResult()
                {
                    RegistrationNumber = model.RegistrationNumber,
                    RollNumber = model.RollNumber,
                    DateOfBirth = model.DateOfBirth.ToString(),
                    EducationBoard = model.EducationBoard,
                    PassingYear = model.PassingYear,
                    EducationType = model.EducationType,

                };
                bool userExist= userService.IsUserExist(boardResult);
                if (userExist)
                {
                    model.ErrorMessage = "User already exist !";
                    return View(model);
                }
                bool result = false;
                int passingYear = Convert.ToInt32(model.PassingYear);
                string olevelEdT = "4";
                int yearDifference = passingYear - Convert.ToDateTime(model.DateOfBirth).Year;

                if (12> yearDifference)
                {
                    model.ErrorMessage = "Passing Year & Date of Birth must be Valid.!!";
                    return View(model);
                }
                if (passingYear > 1995)
                {
                    if (model.EducationType != olevelEdT)
                    {
                        var boardresultInfo = await CheckEducationBoardResult(boardResult);
                        if (boardresultInfo == null)
                        {
                            model.ErrorMessage = "Your provided information is not valid !";
                            return View(model);
                        }
                        applicant.FirstName = boardresultInfo.Name;
                        applicant.LastName = boardresultInfo.Name;
                        
                    }
                }
                
                string userId = userService.SaveApplicantUser(applicant);
                var user = userManager.FindByIdAsync(userId).Result;
                var token = userManager.GenerateChangePhoneNumberTokenAsync(user.Id, model.PhoneNumber).Result;
                var message = "Your Security code is :"+token;
                await userManager.SendSmsAsync(user.Id, message);
                if (!string.IsNullOrWhiteSpace(userId))
                {
                 
                    return Redirect("~/core/authentication/verify-phone-number");
                }

            }
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult CheckExistingEmail(string email)
        {
            try
            {
                bool isExist = userService.IsEmailExists(email);
                return Json(!isExist, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult CheckExistingPhone(string phoneNumber)
        {
            try
            {
                bool isExist = userService.IsPhoneExists(phoneNumber.Replace(" ",""));
                return Json(!isExist, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<BoardResultModel> CheckEducationBoardResult(EducationBoardResult model)
        {
            string baseUrl = PortalConfig.EductionBoradResultUri;
            var url = baseUrl + "/api/admin/board-results/check-applicant-information";
            BoardResultModel boardResult=new BoardResultModel();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.PostAsJsonAsync(url, model).Result;
                if (response.IsSuccessStatusCode) {
                    var customerJsonString = await response.Content.ReadAsStringAsync();
                    boardResult = JsonConvert.DeserializeObject<ResponseMessage<BoardResultModel>>(custome‌​rJsonString).Result;
                }
            }
            return boardResult;
        }
    }
}