using Infinity.Ers.Api.Core;

using Infinity.Ers.Dbf;
using Infinity.Ers.ExceptionHelper;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;


using System.Web.Http;
using System.Web.Http.Cors;
using System.Web;
using Infinity.Ers.ApplicationService;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Controllers
{/// <summary>
 /// Blood Group API Controller
 /// </summary>
    [RoutePrefix(AdminRoutePrefix.DbfExtractions)]
    [EnableCors("*", "*", "*")]
    public class DbfExtractionsController : BaseController
    {
        private readonly IReportService reportService;
        private readonly ICircularService circularService;
        /// <summary>
        /// DbfExtractionsController constructor with ICircularService,IReportService
        /// </summary>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name="reportService">Instance of IReportService</param>
        public DbfExtractionsController(ICircularService circularService, IReportService reportService)
        {
            this.reportService = reportService;
            this.circularService = circularService;
        }
        /// <summary>
        /// Exact data in dbf format
        /// </summary>
        /// <returns>Return dbf formatted applicants information</returns>
        [HttpGet]
        [Route("get-dbf-extractions")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetDbfList()
        {
            var dbfList = new[]
            {
                new {value="1",text="Applicant"}
            };
            return Ok(new ResponseMessage<object>
            {
                Result = dbfList
            });
        }

        /// <summary>
        /// Download dbf format data
        /// </summary>
        /// <returns>Download dbf formatted applicants information</returns>
        [HttpGet]
        [Route("get-download-dbf-extractions")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        [AllowAnonymous]
        public HttpResponseMessage GetDataBaseFile(int id)
        {
            DataTable dt = reportService.GetApplicants();
            //if (string.IsNullOrWhiteSpace(fileName))
            //{
            //    throw new InfinityArgumentMissingException("File not found");
            //}
            //    DbfFileFormat.Write(@"D:\yourFile.DBF", dt, Encoding.Default);

            string fileDownloadFolder = HttpContext.Current.Server.MapPath("~/App_Data");
            string filePath = Path.Combine(fileDownloadFolder, "ApplicantList.dbf");
            DbfFileFormat.Write(filePath, dt, Encoding.ASCII);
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
                    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/dbf");
                    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    httpResponseMessage.Content.Headers.ContentDisposition.FileName = "databasefile.dbf";
                    httpResponseMessage.StatusCode = HttpStatusCode.OK;
                    return httpResponseMessage;
                }
            }
        }

        /// <summary>
        /// Download circular wise applicants inoformation in dbf format
        /// </summary>
        /// <returns>Return circular wise applicants inoformation in dbf format</returns>
        [HttpGet]
        [Route("download-dbf-get-circular-wise-applicants")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage GetCircularWiseApplicantListDataBaseFile(int circularId, int circularDetailId)
        {
            DataTable dt = reportService.GetCircularWiseApplicantListDataBaseFile(circularId, circularDetailId);

            string fileDownloadFolder = HttpContext.Current.Server.MapPath("~/App_Data");
            string filePath = Path.Combine(fileDownloadFolder, "databasefile.dbf");
            DbfFileFormat.Write(filePath, dt, Encoding.ASCII);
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
                    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/dbf");
                    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    httpResponseMessage.Content.Headers.ContentDisposition.FileName = "CircularWiseApplicants.dbf";
                    httpResponseMessage.StatusCode = HttpStatusCode.OK;
                    return httpResponseMessage;
                }
            }
        }

    }
}
