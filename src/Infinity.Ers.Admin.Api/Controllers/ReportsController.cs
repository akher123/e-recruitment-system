using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration.Data;
using Infinity.Ers.Configuration.Models;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

using System.Web.Http.Cors;



namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Report API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Reports)]
    [EnableCors("*", "*", "*")]
    public class ReportsController : BaseController
    {
        private readonly IReportService reportService;
        /// <summary>
        /// ReportsController constructor with IReportService
        /// </summary>
        /// <param name="reportService">Instance of IReportService</param>
        public ReportsController(IReportService reportService)
        {
            this.reportService = reportService;
        }

        /// <summary>
        /// Get all Report names
        /// </summary>
        /// <returns>Return list of Report names to populate in dropdown</returns>
        [HttpGet]
        [Route("get-reports")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetReports()
        {
            List<Report> model = ReportConfiguration.GetReportList();

            List<SelectModel> reports = model.Select(x => new SelectModel()
            {
                Value = x.ReportId,
                Text = x.ReportName
            }).OrderBy(x => x.Text).ToList();
            return Ok(new ResponseMessage<List<SelectModel>>

            {
                Result = reports
            });
        }

        /// <summary>
        /// Download a report by reportId and report format like pdf/xls
        /// </summary>
        /// <param name="reportId">reportId</param>
        /// <param name="format">format</param>
        [HttpGet]
        [Route("get-report")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage GetReport(int reportId, string format)
        {
            if (reportId <= 0)
            {
                throw new InfinityArgumentMissingException("Report not found");
            }
            var reportData = reportService.GetReportData(reportId, format);
            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = string.Format("{0}.{1}", ReportConfiguration.GetReport(reportId).ReportTitle, format) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(String.Format("application/{0}", format));
            return response;
        }


        /// <summary>
        /// Download report for applicant eligible post for a circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <param name="userRefId">userRefId</param>
        /// <param name="estatus">estatus</param>
        /// <param name="format">format</param>
        [HttpGet]
        [Route("get-applicant-eligible-post-report")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage GetEligiblePostReport(int circularId, string userRefId, bool estatus, string format)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Circular!");
            }
            var reportData = reportService.GetEligiblePostReport(circularId, userRefId, estatus, format);
            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = string.Format("{0}.{1}", "ApplicntEligiblePost", format) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(String.Format("application/{0}", format));
            return response;
        }


        /// <summary>
        /// Download report for circular wise applicants
        /// </summary>
        /// <param name="circularId">circularId</param>
        [HttpGet]
        [Route("get-circular-wise-application-report")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage GetCircularWiseApplicationSummary(int circularId)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Circular!");
            }
            var reportData = reportService.GetCircularWiseApplicationSummary(circularId, "PDF");
            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = string.Format("{0}.{1}", "CircularStatusReport", "PDF") };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(String.Format("application/{0}", "PDF"));
            return response;
        }

        /// <summary>
        /// Download report for non-cadre circular status
        /// </summary>
        /// <param name="circularId">circularId</param>
        [HttpGet]
        [Route("get-non-cadre-circular-status-report")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage GetNonCircularWiseApplicationsStatus(int circularId)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Circular!");
            }
            byte[] reportData = reportService.GetNonCircularWiseApplicationsStatus(circularId, "PDF");
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = string.Format("{0}.{1}", "NonCadreCircularStatusReport", "PDF") };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(String.Format("application/{0}", "PDF"));
            return response;
        }

    }
}
