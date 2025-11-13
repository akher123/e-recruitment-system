using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// Application API Controller
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Applications)]
    [EnableCors("*", "*", "*")]
    public class ApplicationsController : BaseController
    {
        private readonly ICircularService _circularService;
        private readonly IExaminationCenterService _examinationCenterService;
        private readonly IApplicationStoreService _applicationStoreService;
        private readonly ICadreTypeService _cadreTypeService;
        private readonly ICircularDetailService _circularDetailService;
        private readonly ICircularExamCenterService _circularExamCenterService;
        private readonly ISeatPlanDetailService seatPlanDetailService;
        /// <summary>
        /// ApplicationsController constructor with ICircularService,IExaminationCenterService,IApplicationStoreService,ICadreTypeService
        /// ICircularDetailService,ICircularExamCenterService,ISeatPlanDetailService
        /// </summary>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name="examinationCenterService">Instance of IExaminationCenterService</param>
        /// <param name="applicationStoreService">Instance of IApplicationStoreService</param>
        ///<param name="cadreTypeService">Instance of ICadreTypeService</param>
        ///<param name="circularDetailService">Instance of ICircularDetailService</param>
        ///<param name="circularExamCenterService">Instance of ICircularExamCenterService</param>
        ///<param name="seatPlanDetailService">Instance of ISeatPlanDetailService</param>
        ///</summary>
        public ApplicationsController(ISeatPlanDetailService seatPlanDetailService, ICircularExamCenterService circularExamCenterService, ICircularService circularService, IExaminationCenterService examinationCenterService, IApplicationStoreService applicationStoreService, ICadreTypeService cadreTypeService, ICircularDetailService circularDetailService)
        {
            this.seatPlanDetailService = seatPlanDetailService;
            this._circularService = circularService;
            _examinationCenterService = examinationCenterService;
            _applicationStoreService = applicationStoreService;
            _cadreTypeService = cadreTypeService;
            _circularDetailService = circularDetailService;
            _circularExamCenterService = circularExamCenterService;
        }

        /// <summary>
        /// Get cadre circular for an applicant
        /// </summary>
        /// <returns>Return a single instance of cadre circular</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-cadre-circulars")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreCirculars()
        {
            object circulars = _circularService.GetCadreCirculars();
            return Ok(new ResponseMessage<object>()
            {
                Result = circulars,
            });
        }

        /// <summary>
        /// Get non-cadre circular for an applicant
        /// </summary>
        /// <returns>Return a single instance of non-cadre circular</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-non-cadre-circulars")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreCirculars()
        {
            object circulars = _circularService.GetNonCadreCirculars();
            return Ok(new ResponseMessage<object>()
            {
                Result = circulars,

            });
        }

        /// <summary>
        /// Get non-cadre circular detail information for an applicant
        /// </summary>
        /// <returns>Return a single instance of non-cadre circular detail</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-non-cadre-circular-details")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreCircularDetailsInfo(long circularId)
        {
            object circularDetails = _circularService.GetNonCadreCircularDetail(circularId);
            return Ok(new ResponseMessage<object>()
            {
                Result = circularDetails
            });
        }

        /// <summary>
        /// Get non-cadre application form
        /// </summary>
        /// <returns>Returns non-cadre application form data</returns>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-non-cadre-application-form")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetNonCadreApplicationForm(int circularDetailId)
        {
            NonCadreApplicationViewModel model = new NonCadreApplicationViewModel();
            model.Application = new ApplicationStoreModel();
            model.Application.CircularDetailId = circularDetailId;
            model.ExaminationCenters = await _circularExamCenterService.GetExaminationCentersSelectModelByCircularDetailId(circularDetailId);
            model.PostDetail = _circularService.GetNonCadreApplicationForm(circularDetailId);
            return Ok(new ResponseMessage<NonCadreApplicationViewModel>()
            {
                Result = model,

            });
        }

        /// <summary>
        /// Save non-cadre Application
        /// </summary>
        /// <param name="model">ApplicationStoreModel</param>
        [HttpPost]
        [Route("save-non-cadre-application")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveNonCadreApplication(ApplicationStoreModel model)
        {
            model.ClientIP = HttpContext.Current.Request.UserHostAddress;
            model.CreatedBy = base.UserId;
            model.ApplicationDetails = new List<ApplicationDetailModel>()
            {
               new ApplicationDetailModel()
               {
                   CircularDetailId=model.CircularDetailId,
                   SerialNo=0
               }
            };

            return Ok(new ResponseMessage<bool>()
            {
                Result = await _applicationStoreService.SaveApplication(0, model)
            });
        }

        /// <summary>
        /// Get cadre list for a circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-cadre-application")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetCadreApplicationCadreList(int circularId)
        {
            ApplicationViewModel model = new ApplicationViewModel();
            model.CadreTypes = await _cadreTypeService.GetCadreListSelectModel();
            model.ExamCenters = await _circularExamCenterService.GetExaminationCentersSelectModelByCircularId(circularId);
            model.Applicantion = new ApplicationStoreModel();
            model.Applicantion.CircularId = circularId;
            return Ok(new ResponseMessage<ApplicationViewModel>()
            {
                Result = model

            });
        }

        /// <summary>
        /// Get post list a cadre
        /// </summary>
        /// <param name="cadreTypeId">cadreTypeId</param>
        /// <param name="circularId">circularId</param>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-choice-list")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> GetChoiceList(int cadreTypeId, int circularId)
        {

            return Ok(new ResponseMessage<List<ApplicationDetailModel>>()
            {
                Result = await _circularService.GetCadrePostListAsync(cadreTypeId, circularId)
            });
        }

        /// <summary>
        /// Save cadre Application
        /// </summary>
        /// <param name="model">ApplicationStoreModel</param>
        [HttpPost]
        [Route("save-cadre-application")]
        [Authorize(Roles = Roles.User)]
        public async Task<IHttpActionResult> SaveCadreApplication(ApplicationStoreModel model)
        {
            model.ClientIP = HttpContext.Current.Request.UserHostAddress;
            model.CreatedBy = base.UserId;
            model.ApplicationDetails = model.ApplicationDetails.Select((x, index) => new ApplicationDetailModel()
            {
                CircularDetailId = x.CircularDetailId,
                SerialNo = index + 1
            }).ToList();
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _applicationStoreService.SaveApplication(0, model)
            });
        }

        /// <summary>
        /// Get non-cadre application list 
        /// </summary>
        /// <response code="200"></response>
        [Route("get-non-cadre-application-list")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreApplicationList()
        {
            Object applicationForms = _applicationStoreService.GetNonCadreApplicationList();
            return Ok(new ResponseMessage<Object>
            {
                Result = applicationForms

            });
        }

        /// <summary>
        /// Download non-cadre application form in pdf/xlx format
        /// </summary>
    
        [HttpGet]
        [Route("download-non-cadre-application-form")]
        [Authorize(Roles = Roles.User)]
        public HttpResponseMessage DownloadNonCadreApplicationForm(long applicationId, int circularDetailId)
        {
            var reportData = _applicationStoreService.DownloadNonCadreApplicationForm(applicationId, circularDetailId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "NonCadreApplicationForm.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }

        /// <summary>
        /// Get cadre application list 
        /// </summary>
        /// <response code="200"></response>
        [Route("get-cadre-application-list")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreApplicationForm()
        {
            Object applicationForms = _applicationStoreService.GetCadreApplicationList();
            return Ok(new ResponseMessage<Object>
            {
                Result = applicationForms
            });
        }

        /// <summary>
        /// Download cadre application form in pdf/xlx format
        /// </summary>
        [HttpGet]
        [Route("download-cadre-application-form")]
        [Authorize(Roles = Roles.User)]
        public HttpResponseMessage DownloadCadreApplicationForm(long applicationId)
        {
            var reportData = _applicationStoreService.DownloadCadreApplicationForm(applicationId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "CadreApplicationForm.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }


        /// <summary>
        /// Get non-cadre application form 
        /// </summary>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-non-cadre-admit-card")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreAdmitCard()
        {
            Object nonCadreAdmitCards = _applicationStoreService.GetNonCadreAdmitCard();
            return Ok(new ResponseMessage<Object>
            {
                Result = nonCadreAdmitCards
            });
        }


        /// <summary>
        /// Download non-cadre admit card in pdf/xlx format by applicationId
        /// </summary>
        /// <param name="applicationId">applicationId</param>
        [HttpGet]
        [Route("download-non-cadre-admit-card")]
        [Authorize(Roles = Roles.User)]
        public HttpResponseMessage DownloadNonCadreAdmitCard(long applicationId)
        {
            var reportData = _applicationStoreService.DownloadNonCadreAdmitCard(applicationId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "NonCadreAdmitCard.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }


        /// <summary>
        /// Download cadre admit card in pdf/xlx format by applicationId
        /// </summary>
        [HttpGet]
        [Route("get-cadre-admit-card")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreAdmitCard()
        {
            Object cadreAdmitCards = _applicationStoreService.GetCadreAdmitCard();
            return Ok(new ResponseMessage<Object>
            {
                Result = cadreAdmitCards
            });
        }

        /// <summary>
        /// Download cadre admit card in pdf/xlx format by applicationId
        /// </summary>
        /// <param name="applicationId">applicationId</param>
        [HttpGet]
        [Route("download-cadre-admit-card")]
        [Authorize(Roles = Roles.User)]
        public HttpResponseMessage DownloadCadreAdmitCard(long applicationId)
        {
            var reportData = _applicationStoreService.DownloadCadreAdmitCard(applicationId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "CadreAdmitCard.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }

        /// <summary>
        /// Download uploaded file in pdf/xlx format by file name
        /// </summary>
        /// <param name="fileName">fileName</param>
        [HttpGet]
        [Route("download-file/{fileName}")]
        public HttpResponseMessage DownloadFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new InfinityArgumentMissingException("File not found");
            }
            string root = ConfigurationResolver.Get().CircularUploadFolder;
            string filePath = Path.Combine(root, fileName);
            if (!File.Exists(filePath))
            {
                throw new InfinityArgumentMissingException("File not found");
            }

            using (MemoryStream ms = new MemoryStream())
            {
                using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] bytes = new byte[file.Length];
                    file.Read(bytes, 0, (int)file.Length);
                    ms.Write(bytes, 0, (int)file.Length);

                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                    httpResponseMessage.Content = new ByteArrayContent(bytes.ToArray());
                    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    httpResponseMessage.Content.Headers.ContentDisposition.FileName = fileName;
                    httpResponseMessage.StatusCode = HttpStatusCode.OK;
                    return httpResponseMessage;
                }
            }
        }


        /// <summary>
        /// Get non-cadre seatplan data 
        /// </summary>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-seat-plans")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetNonCadreSeatPlan()
        {
            Object SeatPlans = seatPlanDetailService.GetNonCadreSeatPlan();
            return Ok(new ResponseMessage<object>
            {
                Result = SeatPlans
            });
        }

        /// <summary>
        /// Get cadre seatplan data 
        /// </summary>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-cadre-seat-plans")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetCadreSeatPlan()
        {
            Object SeatPlans = seatPlanDetailService.GetCadreSeatPlan();
            return Ok(new ResponseMessage<object>
            {
                Result = SeatPlans
            });
        }

        /// <summary>
        /// Get not eligible post in a circular for an applicant
        /// </summary>
        /// <response code="200"></response>
        [HttpGet]
        [Route("get-not-eligible-posts")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetEligiblePosts(int circularId)
        {
            var posts = _circularService.GetEligiblePosts(circularId);
            return Ok(new ResponseMessage<object>()
            {
                Result = posts,
            });
        }

    }
}
