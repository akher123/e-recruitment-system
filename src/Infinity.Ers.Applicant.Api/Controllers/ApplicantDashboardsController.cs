using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
using Infinity.Ers.ApplicationService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Applicant.Api.Controllers
{
    /// <summary>
    /// ApplicantDashboard API Controller 
    /// </summary>
    [RoutePrefix(ApplicantRoutePrefix.Dashboards)]
    [EnableCors("*", "*", "*")]
    public class ApplicantDashboardsController : BaseController
    {
        private readonly IApplicantService _applicantService;
        /// <summary>
        /// ApplicantDashboardsController constructor with IApplicantService
        /// </summary>
        /// <param name="applicantService">Instance of IApplicantService</param>
        public ApplicantDashboardsController(IApplicantService applicantService)
        {
            _applicantService = applicantService;
        }

        /// <summary>
        /// Get all DashBoard Information
        /// </summary>
        ///<returns>Returns an object that contains all dashboard information</returns>
        ///<response code="200"></response>
        [HttpGet]
        [Route("get-dashboard-data")]
        [Authorize(Roles = Roles.User)]
        public IHttpActionResult GetDashBoardInformation()
        {
            return Ok(new ResponseMessage<object>()
            {
                Result = _applicantService.GetApplicantDashboard()
            });
        }
    }
}
