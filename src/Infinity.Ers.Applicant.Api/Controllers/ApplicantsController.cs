using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.ExceptionHelper;

using System.Drawing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// Applicant API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Applicants)]
    [EnableCors("*", "*", "*")]
    public class ApplicantsController : BaseController
    {
        private readonly IApplicantService applicantService;
        private readonly IBloodGroupService bloodGroupService;
        private readonly IEmploymentService employmentService;
        private readonly IEmploymentTypeService employmentTypeService;
        private readonly IEthnicGroupService ethnicGroupService;
        private readonly IHandicappedService handicappedService;
        private readonly IFreedomFighterService freedomFighterService;
        private readonly IReligionService religionService;
        private readonly IGenderService genderService;
        private readonly ICountryService countryService;
        private readonly IMaritalTypeService maritalTypeService;
        private readonly IDistrictService districtService;
        private readonly IUpazillaService upazillaService;
        private readonly IEducationalQualificationService educationalQualificationService;
        private readonly ITrainingService trainingService;
        private readonly IMembershipService membershipService;
        private readonly IApplicantFileService applicantFileService;
        private readonly IFaqQuestionService faqQuestionService;
        private readonly IFaqAnswerService faqAnswerService;
        private readonly IBoardResultService boardResultService;

        /// <summary>
        /// BloodGroupsController constructor with IBloodGroupService
        /// </summary>
        /// <param name="faqAnswerService">Instance of IFaqAnswerService</param>
        /// <param name="faqQuestionService">Instance of IFaqQuestionService</param>
        /// <param name="applicantService">Instance of IApplicantService</param>
        ///<param name="bloodGroupService">Instance of IBloodGroupService</param>
        ///<param name="employmentTypeService">Instance of IEmploymentTypeService</param>
        ///<param name="ethnicGroupService">Instance of IEthnicGroupService</param>
        ///<param name="genderService">Instance of IGenderService</param>
        /// <param name="countryService">Instance of ICountryService</param>
        /// <param name="handicappedService">Instance of IHandicappedService</param>
        /// <param name="freedomFighterService">Instance of IFreedomFighterService</param>
        /// <param name="religionService">Instance of IReligionService</param>
        /// <param name="maritalTypeService">Instance of IMaritalTypeService</param>
        /// <param name="districtService">Instance of IDistrictService</param>
        /// <param name="upazillaService">Instance of IUpazillaService</param>
        /// <param name="educationalQualificationService">Instance of IEducationalQualificationService</param>
        /// <param name="employmentService">Instance of IEmploymentService</param>
        /// <param name="membershipService">Instance of IMembershipService</param>
        ///  <param name="trainingService">Instance of ITrainingService</param>     
        ///  <param name="applicantFileService">Instance of IApplicantFileService</param> 
        ///  <param name="boardResultService">Instance of IBoardResultService</param>  
        public ApplicantsController(
            IFaqAnswerService faqAnswerService,
            IFaqQuestionService faqQuestionService,
            IApplicantService applicantService,
            IBloodGroupService bloodGroupService,
            IEmploymentTypeService employmentTypeService,
            IEthnicGroupService ethnicGroupService,
            IGenderService genderService,
            ICountryService countryService,
            IHandicappedService handicappedService,
            IFreedomFighterService freedomFighterService,
            IReligionService religionService,
            IMaritalTypeService maritalTypeService,
            IDistrictService districtService,
            IUpazillaService upazillaService,
            IEducationalQualificationService educationalQualificationService,
            IEmploymentService employmentService,
            ITrainingService trainingService,
            IMembershipService membershipService,
             IApplicantFileService applicantFileService,
             IBoardResultService boardResultService
            )
        {
            this.faqAnswerService = faqAnswerService;
            this.applicantService = applicantService;
            this.bloodGroupService = bloodGroupService;
            this.employmentTypeService = employmentTypeService;
            this.ethnicGroupService = ethnicGroupService;
            this.genderService = genderService;
            this.countryService = countryService;
            this.handicappedService = handicappedService;
            this.freedomFighterService = freedomFighterService;
            this.religionService = religionService;
            this.maritalTypeService = maritalTypeService;
            this.districtService = districtService;
            this.upazillaService = upazillaService;
            this.educationalQualificationService = educationalQualificationService;
            this.employmentService = employmentService;
            this.trainingService = trainingService;
            this.membershipService = membershipService;
            this.applicantFileService = applicantFileService;
            this.faqQuestionService = faqQuestionService;
            this.boardResultService = boardResultService;
        }

        /// <summary>
        /// Get an Applicant 
        /// </summary>
        /// <returns>Return a single instance of Applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-applicant")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetApplicant()
        {

            ApplicantViewModel model = new ApplicantViewModel();
            model.BloodGroups = await bloodGroupService.GetBloodGroupSelectModels();
            model.Disablities = await handicappedService.GetHandicappedSelectModels();
            model.FreedomFighters = await freedomFighterService.GetFreedomFighterSelectModels();
            model.Religions = await religionService.GetReligionSelectModels();
            model.EthnicMinorities = await ethnicGroupService.GetEthnicGroupSelectModels();
            model.Genders = await genderService.GetGenderSelectModels();
            model.MaritalTypes = await maritalTypeService.GetMaritalTypeSelectModels();
            model.Countries = await countryService.GetCountrySelectModels();
            model.Applicant = await applicantService.GetApplicant();
            model.Districts = await districtService.GetDistrictSelectModel();

            ClaimsIdentity identity = HttpContext.Current.User.Identity as ClaimsIdentity;
            Claim emailCliam = identity.Claims.FirstOrDefault(x => x.Type == "email");
            Claim phoneCliam = identity.Claims.FirstOrDefault(x => x.Type == "phone_number");

            model.Applicant.Email = emailCliam.Value.Trim();
            model.Applicant.MobileNumber = phoneCliam.Value.Trim();


            if (model.Applicant.ApplicantName != null)
            {
                model.Applicant.IsVarified = true;
                model.PerUpazilas = await upazillaService.GetUpazilaSelectModelByDistrict(model.Applicant.Address.DistrictId);
                model.PreUpazilas = await upazillaService.GetUpazilaSelectModelByDistrict(model.Applicant.Address1.DistrictId);
            }
            else
            {
                EducationBoardResult result = this.GetEducationBoardResult();
                if (result != null)
                {
                    BoardResultModel boardResult = this.GetBoadResult(result);
                    if (boardResult != null)
                    {
                        model.Applicant.ApplicantName = boardResult.Name;
                        model.Applicant.FatherName = boardResult.FatherName;
                        model.Applicant.MotherName = boardResult.MotherName;
                        model.Applicant.DateOfBirth = boardResult.DateOfBirth;
                    }
                    else
                    {
                        model.Applicant.DateOfBirth = Convert.ToDateTime(result.DateOfBirth);
                    }
                }
               
                model.Applicant.IsVarified = result.IsVarified;
                model.PerUpazilas = new List<CodeSelectModel>();
                model.PreUpazilas = new List<CodeSelectModel>();
            }

            return Ok(new ResponseMessage<ApplicantViewModel>()
            {
                Result = model
            });
        }


        /// <summary>
        /// Get an Applicant's detail information
        /// </summary>
        /// <returns>Return a single instance of Applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-applicant-detail")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetApplicantDetail()
        {

            ApplicantModel model = await applicantService.GetApplicant();

            ClaimsIdentity identity = HttpContext.Current.User.Identity as ClaimsIdentity;
            Claim emailCliam = identity.Claims.FirstOrDefault(x => x.Type == "email");
            Claim phoneCliam = identity.Claims.FirstOrDefault(x => x.Type == "phone_number");

            model.Email = emailCliam.Value.Trim();
            model.MobileNumber = phoneCliam.Value.Trim();
           
                EducationBoardResult result = this.GetEducationBoardResult();
                if (result !=null)
                {
                    BoardResultModel boardResult = this.GetBoadResult(result);
                    if (boardResult != null)
                    {
                        model.ApplicantName = boardResult.Name;
                        model.FatherName = boardResult.FatherName;
                        model.MotherName = boardResult.MotherName;
                        model.DateOfBirth = boardResult.DateOfBirth;
                    }
                    else
                    {
                        model.DateOfBirth = Convert.ToDateTime(result.DateOfBirth);
                    }
                }
               
                model.IsVarified = result.IsVarified;
                
            

            return Ok(new ResponseMessage<ApplicantModel>()
            {
                Result = model
            });
        }


        /// <summary>
        ///Save Applicant
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {applicant} 
        /// }
        /// </remarks>
        /// <param name="model">Applicant</param>
        /// <returns>
        /// a single Applicant object
        /// </returns>
        /// <response code="200">Applicant save successfully</response>
        [HttpPost]
        [ModelValidation]
        [Route("save-applicant")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveApplicant(ApplicantModel model)
        {
            EducationBoardResult edbResult = new EducationBoardResult();
            bool isExist = applicantService.IsExistSscResult(base.UserId.ToGuid(), 3);
            if (!isExist)
            {
                edbResult = GetEducationBoardResult();
            }
            return Ok(new ResponseMessage<ApplicantModel>
            {
                Result = await applicantService.SaveApplicant(model, edbResult)
            });
        }

        //[HttpPost]
        //[ModelValidation]
        //[Route("save-applicant")]
        //[Authorize(Roles = Roles.User)]
        //public async Task<IHttpActionResult> SaveApplicant(ApplicantModel model)
        //{

        //    return Ok(new ResponseMessage<ApplicantModel>
        //    {
        //        Result = await applicantService.SaveApplicant(model)
        //    });
        //}


        /// <summary>
        /// Load Upazilla into dropdown by districtId
        /// </summary>
        /// <returns>Return a list of upazila of a district</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-upazila-upazilas/{districtId:int}")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetUpazilaSelectModelByDistrictId(int districtId)
        {
            return Ok(new ResponseMessage<List<CodeSelectModel>>
            {
                Result = await upazillaService.GetUpazilaSelectModelByDistrict(districtId)
            });
        }

        /// <summary>
        /// Upload an applicant's picture
        /// </summary>
        /// <returns>Returns uploaded file name and its location</returns>
        /// <response code="200"></response>
        [HttpPost]
        [Route("upload-picture")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> UploadPicture()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(System.Net.HttpStatusCode.UnsupportedMediaType);
            }
            string root = ConfigurationResolver.Get().PictureUploadFolder;
            CustomMultipartFormDataStreamProvider provider = new CustomMultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);
            ApplicantFileModel appFile = new ApplicantFileModel();
            MultipartFileData fileInfo = provider.FileData[0];
            var info = new FileInfo(fileInfo.LocalFileName);
            appFile.FileData = File.ReadAllBytes(info.FullName);
            using (var ms = new MemoryStream(appFile.FileData))
            {
                Image img = Image.FromStream(ms);
                Bitmap bm = img.ResizeImage(300, 300);
                if (bm != null)
                {
                    byte[] bytes = (byte[])System.ComponentModel.TypeDescriptor.GetConverter(bm).ConvertTo(bm, typeof(byte[]));
                    appFile.FileData = bytes;
                }
            };
            appFile.ContentType = fileInfo.Headers.ContentType.ToString();
            appFile.FileExtension = Path.GetExtension(fileInfo.LocalFileName);
            appFile.FileType = Convert.ToInt16(FileType.Picture);
            appFile.FileName = Path.GetFileName(fileInfo.LocalFileName);
            await applicantFileService.SaveAppicantFile(appFile);
            var fileModel = new FileModel();
            if (appFile.ApplicantFileId > 0)
            {
                fileModel.FilePath = appFile.FileData.ToBase64ImageUrl(appFile.FileExtension);
                fileModel.FileName = appFile.FileName;
                ApplicantModel model = await applicantService.GetApplicant();
                model.ImageUrl = fileModel.FilePath;
                await applicantService.SaveApplicant(model);
            }
            return Ok(new ResponseMessage<FileModel>
            {
                Result = fileModel
            });
        }

        /// <summary>
        /// Show uploaded picture an applicant
        /// </summary>
        /// <returns>Returns uploaded file name and its location</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-picture")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetPicture()
        {
            ApplicantFileModel imgFile = await applicantFileService.GetApplicantFile(Convert.ToInt16(FileType.Picture));
            var fileModel = new FileModel();
            if (imgFile.ApplicantFileId > 0)
            {
                fileModel.FilePath = imgFile.FileData.ToBase64ImageUrl(imgFile.FileExtension);
                fileModel.FileName = imgFile.FileName;
            }
            return Ok(new ResponseMessage<FileModel>
            {
                Result = fileModel
            });
        }

        /// <summary>
        /// Upload an applicant's signature
        /// </summary>
        /// <returns>Returns uploaded file name and its location</returns>
        /// <response code="200"></response>
        [HttpPost]
        [Route("upload-signature")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> UploadSignature()
        {

            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(System.Net.HttpStatusCode.UnsupportedMediaType);
            }
            string root = ConfigurationResolver.Get().SignatureUploadFolder;
            CustomMultipartFormDataStreamProvider provider = new CustomMultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);
            ApplicantFileModel appFile = new ApplicantFileModel();
            MultipartFileData fileInfo = provider.FileData[0];
            var info = new FileInfo(fileInfo.LocalFileName);
            appFile.FileData = File.ReadAllBytes(info.FullName);
            using (var ms = new MemoryStream(appFile.FileData))
            {
                Image img = Image.FromStream(ms);
                Bitmap bm = img.ResizeImage(300, 80);
                if (bm != null)
                {
                    byte[] bytes = (byte[])System.ComponentModel.TypeDescriptor.GetConverter(bm).ConvertTo(bm, typeof(byte[]));
                    appFile.FileData = bytes;
                }
            };
            appFile.ContentType = fileInfo.Headers.ContentType.ToString();
            appFile.FileExtension = Path.GetExtension(fileInfo.LocalFileName);
            appFile.FileType = Convert.ToInt16(FileType.Signature);
            appFile.FileName = Path.GetFileName(fileInfo.LocalFileName);
            await applicantFileService.SaveAppicantFile(appFile);
            var fileModel = new FileModel();
            if (appFile.ApplicantFileId > 0)
            {
                fileModel.FilePath = appFile.FileData.ToBase64ImageUrl(appFile.FileExtension);
                fileModel.FileName = appFile.FileName;
                ApplicantModel model = await applicantService.GetApplicant();
                model.SignatureUrl = fileModel.FilePath;
                await applicantService.SaveApplicant(model);
            }
            return Ok(new ResponseMessage<FileModel>
            {
                Result = fileModel
            });
        }

        /// <summary>
        /// Show uploaded signature an applicant
        /// </summary>
        /// <returns>Returns uploaded file name and its location</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-signature")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetSignature()
        {
            ApplicantFileModel sigFile = await applicantFileService.GetApplicantFile(Convert.ToInt16(FileType.Signature));
            var fileModel = new FileModel();
            if (sigFile.ApplicantFileId > 0)
            {
                string strBase64 = Convert.ToBase64String(sigFile.FileData);
                fileModel.FilePath = sigFile.FileData.ToBase64ImageUrl(sigFile.FileExtension);
                fileModel.FileName = sigFile.FileName;
            }
            return Ok(new ResponseMessage<FileModel>
            {
                Result = fileModel
            });
        }


        /// <summary>
        /// Get applicant's resume
        /// </summary>
        /// <returns>Returns applicant's basic information, his address,education qualification, employments,trainings,membership, age</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-resume")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetResume()
        {
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            ResumeViewModel model = new ResumeViewModel();
            model.Applicant = await applicantService.GetApplicant();
            model.EducationQualifications = educationalQualificationService.GetEducationalQualifications();
            model.Employments = employmentService.GetEmployments();
            model.Trainings = trainingService.GetTrainings();
            model.Memberships = membershipService.GetMemberships();
            model.Age = model.Applicant.DateOfBirth.ToPeriod(DateTime.Now);
            return Ok(new ResponseMessage<ResumeViewModel>
            {
                Result = model

            });
        }


        ///<summary>
        /// Download applicant's resume
        /// </summary>
        /// <returns>Returns applicant's resume in pdf/ xls format</returns>
       
        [HttpGet]
        [Route("download-resume")]
        [Authorize(Roles = Roles.User)]
        public HttpResponseMessage DownloadResume()
        {
            var reportData = applicantService.DownloadResume();

            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "ApplicantResume.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            return response;
        }

        ///<summary>
        /// Get non-cadre examination result of an applicant
        /// </summary>
        /// <returns>Returns non-cadre examination result of an applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-results")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetResults()
        {
            Object Results = applicantService.GetResults();
            return Ok(new ResponseMessage<object>
            {
                Result = Results
            });
        }


        ///<summary>
        /// Get cadre examination result of an applicant
        /// </summary>
        /// <returns>Returns cadre examination result of an applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-cadre-results")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreResults()
        {
            Object Results = applicantService.GetCadreResults();
            return Ok(new ResponseMessage<object>
            {
                Result = Results
            });
        }

        ///<summary>
        /// Get frequestly ask question for an applicant
        /// </summary>
        /// <returns>Returns frequestly ask question for an applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-faqs")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetFAQs()
        {
            List<SelectModel> faqs = faqQuestionService.GetFaqQuestionSelectModel();
            return Ok(new ResponseMessage<object>
            {
                Result = faqs
            });
        }


        ///<summary>
        /// Get frequestly ask question answer for an applicant
        /// </summary>
        /// <returns>Returns frequestly ask question answer for an applicant</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-answer-by-question")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetFaqAnswerByQuestion(int faqQuestionId)
        {
            List<FaqAnswerModel> answers = faqAnswerService.GetFaqAnswersByQuestion(faqQuestionId);
            return Ok(new ResponseMessage<object>
            {
                Result = answers
            });
        }
        /// <summary>
        /// User wise Education Board Result Returen from identity user 
        /// </summary>
        /// <returns></returns>
        private EducationBoardResult GetEducationBoardResult()
        {
            string baseUrl = PortalConfig.IdentityUri;
            var url = baseUrl + "/api/Configuration/users/get-user-board-result?userId=" + base.UserId;
            EducationBoardResult result = new EducationBoardResult();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var customerJsonString = response.Content.ReadAsStringAsync().Result;
                    result = JsonConvert.DeserializeObject<ResponseMessage<EducationBoardResult>>(customerJsonString).Result;
                }
            }
            return result;
        }


        private BoardResultModel GetBoadResult(EducationBoardResult education)
        {
            return boardResultService.GetSSCBoardResult(education.EducationBoard, education.EducationType, education.PassingYear, education.RegistrationNumber, education.RollNumber);
        }

    }
}
