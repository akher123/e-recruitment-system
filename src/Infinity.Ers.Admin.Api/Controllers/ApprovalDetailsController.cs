using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{ /// <summary>
  /// ApprovalDetails API Controller
  /// </summary>
    [RoutePrefix(AdminRoutePrefix.ApprovalDetails)]
    [EnableCors("*", "*", "*")]
    public class ApprovalDetailsController : BaseController
    {
        private readonly IApprovalDetailService approvalDetailService;
        private readonly IEmployeeService employeeService;
        /// <summary>
        /// ApprovalDetailsController constructor with IApprovalDetailService
        /// </summary>
        /// <param name="approvalDetailService">Instance of IApprovalDetailService</param>
        /// <param name="employeeService">Instance of IEmployeeService</param>
        public ApprovalDetailsController(IApprovalDetailService approvalDetailService, IEmployeeService employeeService)
        {
            this.approvalDetailService = approvalDetailService;
            this.employeeService = employeeService;
        }

        /// <summary>
        /// Get cadre approvals
        /// </summary>
        /// <returns>Return list of instances of cadre circular for approving</returns>
        [HttpGet]
        [Route("get-cadre-circular-approvals")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCadreCircularProcess()
        {
            List<CircularModel> circulars = approvalDetailService.GetProcssCirculars((int)CircularType.Cadre);
            return Ok(new ResponseMessage<List<CircularModel>>()
            {
                Result = circulars
            });
        }

        /// <summary>
        /// Get non-cadre approvals
        /// </summary>
        /// <returns>Return list of instances of  non-cadre circular for approving</returns>
        [HttpGet]
        [Route("get-non-cadre-circular-approvals")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetNonCadreCircularProcess()
        {
            List<CircularModel> circulars = approvalDetailService.GetProcssCirculars((int)CircularType.NonCadre);
            return Ok(new ResponseMessage<List<CircularModel>>()
            {
                Result = circulars
            });
        }

        /// <summary>
        /// Get approval details 
        /// </summary>
        /// <returns>Return list of instances of  non-cadre circular for approving</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-approval-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetApprovalDetail(int circularId)
        {
            ApprovalDetailViewModel vm = new ApprovalDetailViewModel();
            vm.LoggedInUserRole = ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault();
            vm.Process = approvalDetailService.GetProcessSelectModelsByCircular(circularId);

            vm.ApprovalDetail = approvalDetailService.GetApprovalDetailByCircular(circularId);
            vm.ReceiverEmployees = employeeService.GetReceiverEmployeSelectModel(vm.ApprovalDetail.ReceiverId.ToString());
            vm.SenderEmployees = employeeService.GetSenderEmployeSelectModel(vm.ApprovalDetail.SenderId.ToString());
            return Ok(new ResponseMessage<ApprovalDetailViewModel>()
            {
                Result = vm
            });
        }

        /// <summary>
        /// Save approval details
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {approvalDetail} 
        /// }
        /// </remarks>
        /// <param name="model">ApprovalDetail</param>
        /// <returns>
        /// a single ApprovalDetail object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-approval-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveApprovalDetail([FromBody] ApprovalDetailModel model)
        {
            return Ok(new ResponseMessage<ApprovalDetailModel>
            {
                Result = await approvalDetailService.SaveApprovalDetail(0, model)
            });
        }
    }
}
