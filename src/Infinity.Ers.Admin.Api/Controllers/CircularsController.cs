using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;
using System;
using System.IO;
using System.Web;
using Infinity.Ers.Configuration;
using System.Data;
using Infinity.Ers.Dbf;
using System.Text;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Circular API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Circulars)]
    [EnableCors("*", "*", "*")]
    public class CircularsController : BaseController
    {
        private readonly ICircularService _circularService;
        private readonly ICircularDetailService circularDetailService;
        private readonly ICircularExamCenterService circularExamCenterService;
        private readonly IMinistryService ministryService;
        private readonly IReportService reportService;
        /// <summary>
        /// CircularsController constructor with ICircularService
        /// </summary>
        /// <param name="reportService">Instance of IReportService</param>
        /// <param name="circularDetailService">Instance of ICircularDetailService</param>
        /// <param name="ministryService">Instance of IMinistryService</param>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name="circularExamCenterService">Instance of ICircularExamCenterService</param>

        public CircularsController(IReportService reportService, ICircularDetailService circularDetailService, IMinistryService ministryService, ICircularService circularService, ICircularExamCenterService circularExamCenterService)
        {
            this._circularService = circularService;
            this.circularExamCenterService = circularExamCenterService;
            this.ministryService = ministryService;
            this.circularDetailService = circularDetailService;
            this.reportService = reportService;
        }
        /// <summary>
        /// Get all Circulars
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{circular}],
        ///  total: total number of circular
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Circular object</returns>
        [HttpGet]
        [Route("get-circulars")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCirculars(int ps, int pn, string qs)
        {
            int total = 0;
            List<CircularModel> circulars = _circularService.Getcirculars((int)CircularType.Cadre, ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<CircularModel>>()
            {
                Result = circulars,
                Total = total
            });
        }
        /// <summary>
        /// Get Circular by Id 
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return a single instance of Circular</returns>
        [HttpGet]
        [Route("get-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircular(long circularId)
        {
            CircularViewModel vm = new CircularViewModel();
            vm.Circular = await _circularService.GetCircular(circularId);
            vm.Ministries = await ministryService.GetMinistrySelectModels((int)CircularType.Cadre);
            vm.ExaminationCenters = _circularService.GetCircularExamCenters(circularId, 0);
            if (circularId == 0)
            {
                vm.Circular.RefId = _circularService.GetNewCircularRefId((int)CircularType.Cadre);
            }

            return Ok(new ResponseMessage<CircularViewModel>
            {
                Result = vm
            });
        }
        /// <summary>
        /// Save Circular
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circular} 
        /// }
        /// </remarks>
        /// <param name="model">Circular</param>
        /// <returns>
        /// a single Circular object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveCircular([FromBody] CircularViewModel model)
        {
            model.Circular.CreatedBy = base.UserId;
            model.Circular.CircularType = (int)CircularType.Cadre;
            model.Circular.ProcessCode = XStatus.C.ToString();
            model.Circular.ReceiverId = model.Circular.CreatedBy.ToGuid();
            List<ExaminationCenterModel> excList = model.ExaminationCenters.Where(x => x.IsActive).ToList();
            if (excList.Any())
            {
                var respon = await _circularService.SaveCircular(0, model.Circular);
                var circExcList = excList.Select(x => new CircularExamCenterModel
                {
                    CircularDetailId = 0,
                    CreatedBy = model.Circular.CreatedBy,
                    CreatedDate = DateTime.Now,
                    CircularId = respon.CircularId,
                    ExaminationCenterId = x.ExaminationCenterId,
                    IsActive = true
                }).ToList();
                circularExamCenterService.Save(respon.CircularId, 0, circExcList);
                return Ok(new ResponseMessage<CircularModel>
                {
                    Result = respon
                });
            }
            else
            {
                throw new InfinityArgumentMissingException("Please Select exammination centre");
            }


        }
        /// <summary>
        /// Update Circular
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circular} 
        /// }
        /// </remarks>
        /// <param name="circularId">circularId</param>
        /// <param name="model">Circular</param>
        /// <returns>A newly created Circular</returns>
        /// <response code="201">Returns the updated Circular</response>
        /// <response code="400">If the Circular is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-circular/{circularId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateCircular(long circularId, [FromBody] CircularViewModel model)
        {
            model.Circular.ModifiedBy = base.UserId;
            model.Circular.CircularType = (int)CircularType.Cadre;
            var respon = await _circularService.SaveCircular(circularId, model.Circular);
            List<ExaminationCenterModel> excList = model.ExaminationCenters.Where(x => x.IsActive).ToList();
            if (excList.Any())
            {
                var cerExcList = excList.Where(x => x.IsActive).Select(x => new CircularExamCenterModel
                {
                    CircularDetailId = 0,
                    CircularId = respon.CircularId,
                    ExaminationCenterId = x.ExaminationCenterId,
                    IsActive = true,
                    ModifiedBy = model.Circular.ModifiedBy,
                    ModifiedDate = DateTime.Now,
                    CreatedBy = model.Circular.ModifiedBy,
                    CreatedDate = DateTime.Now
                }).ToList();
                circularExamCenterService.Save(respon.CircularId, 0, cerExcList);
                return Ok(new ResponseMessage<CircularModel>
                {
                    Result = respon
                });
            }
            else
            {
                throw new InfinityArgumentMissingException("Please Select exammination centre");
            }


        }
        /// <summary>
        /// Delete a Circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-circular/{circularId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteCircular(long circularId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _circularService.DeleteCircular(circularId)
            });
        }

        /// <summary>
        /// Download a circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Download a circular in pdf or xls format</returns>
        [HttpGet]
        [Route("circular-report/{circularId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage CircularReport(long circularId)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("File not found");
            }
            var reportData = _circularService.GetCircularReport(circularId);

            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "CircularReport.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }


        /// <summary>
        /// Download uploaded circular 
        /// </summary>
        /// <param name="fileName">fileName</param>
        /// <returns>Download a uploaded circular in pdf or xls format</returns>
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
        /// Get active Circular
        /// </summary>
        /// <returns>Return list of active circulars</returns>
        [HttpGet]
        [Route("get-active-circulars")]
        [Authorize(Roles = Roles.User + "," + Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCircularList()
        {
            List<CircularModel> circulars = _circularService.GetCircularList();
            return Ok(new ResponseMessage<List<CircularModel>>()
            {
                Result = circulars,
            });
        }
        /// <summary>
        /// Populate dropdown data for circular
        /// </summary>
        /// <returns>List of circular populated in dropdown</returns>
        [HttpGet]
        [Route("get-circular-select-models")]
        [Authorize(Roles = Roles.User + "," + Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircularSelectModel()
        {
            List<SelectModel> circulars = await _circularService.GetCircularSelectModels();
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = circulars,
            });
        }
        /// <summary>
        /// Get Circular by Circular Type
        /// </summary>
        /// <param name="circularType">circularType</param>
        /// <returns>Return List of circular of a circular type</returns>
        [HttpGet]
        [Route("get-circular-by-circular-type")]
        [Authorize(Roles = Roles.User + "," + Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircularByCircularType(int circularType)
        {
            List<SelectModel> circulars = await _circularService.GetCircularByCircularType(circularType);
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = circulars,
            });
        }

        /// <summary>
        /// Populate dropdown data for circularDetail by circularId
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return List of circularDetail of a circular type</returns>
        [HttpGet]
        [Route("circular-detail-select-models-by-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircularDetailSeletModelsByCircular(int circularId)
        {
            List<SelectModel> circularDetails = await circularDetailService.GetCircularDetailSelectModelByCircular(circularId);
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = circularDetails,
            });
        }

    }
}
