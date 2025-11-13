using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// AdminDashboards API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.DashBoards)]
    [EnableCors("*", "*", "*")]
    public class AdminDashboardsController : BaseController
    {
        private readonly IAdminDashboardService _adminDashboardService;
        private readonly ICircularService _circularService;
        /// <summary>
        /// AdminDashboardsController constructor with IAdminDashboardService
        /// </summary>
        /// <param name="adminDashboardService">Instance of IAdminDashboardService</param>
        /// /// <param name="circularService">Instance of ICircularService</param>
        public AdminDashboardsController(IAdminDashboardService adminDashboardService, ICircularService circularService)
        {
            _adminDashboardService = adminDashboardService;
            _circularService = circularService;
        }
        /// <summary>
        /// Get all admin dashboard information
        /// </summary>
        /// <returns>Return information like total number registered applicants, current cadre circulars, current non-cadre circulars, notifications</returns>
        [HttpGet]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        [Route("get-dashboard-data")]
        public IHttpActionResult GetAdminDashboard()
        {
            AdminDashBoardViewModel model = new AdminDashBoardViewModel();
            model.TotalRegisteredApplicants = _adminDashboardService.GetTotalRegisteredApplicants();
            model.CadreCirculars = _adminDashboardService.GetCadreCircular();
            model.NonCadreCirculars = _adminDashboardService.GetNonCadreCircular();
            model.Notification = _adminDashboardService.GetNotifications();
            return Ok(new ResponseMessage<AdminDashBoardViewModel>()
            {
                Result = model
            });
        }
        /// <summary>
        /// Get CadreCircular by Id 
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return a Circular information of a circular</returns>
        [HttpGet]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        [Route("get-cadre-circular-detail-information")]
        public IHttpActionResult GetCadreCircularDetails(long circularId)
        {
            AdminDashBoardViewModel model = new AdminDashBoardViewModel();
            model.CadreCircularDetails = _adminDashboardService.GetCadreCircularDetails(circularId);
            return Ok(new ResponseMessage<AdminDashBoardViewModel>()
            {
                Result = model
            });
        }
        /// <summary>
        /// Get circularDetail by Id 
        /// </summary>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <returns>Return a circularDetail information of a circular</returns>
        [HttpGet]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        [Route("get-non-cadre-circular-detail-information")]
        public IHttpActionResult GetNonCadreCircularDetails(long circularDetailId)
        {
            AdminDashBoardViewModel model = new AdminDashBoardViewModel();
            model.NonCadreCircularDetails = _adminDashboardService.GetNonCadreCircularDetails(circularDetailId);
            return Ok(new ResponseMessage<AdminDashBoardViewModel>()
            {
                Result = model
            });
        }
    }
}
