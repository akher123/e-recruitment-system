using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// ApplicantResultViewModel is a container that contains list of circular, list of process, list of employees, and a single instance of approvalDetail
    /// </summary>
    public class ApprovalDetailViewModel
    {
        /// <summary>
        /// Circulars represent list of Circular
        /// </summary>
        public List<CircularModel> Circulars { get; set; }
        /// <summary>
        /// Process represent list of Process
        /// </summary>
        public List<SelectModel> Process { get; set; }
        /// <summary>
        /// Employees represent list of Employee
        /// </summary>
        public IEnumerable<dynamic> ReceiverEmployees { get; set; }
        /// Employees represent list of Employee
        /// </summary>
        public IEnumerable<dynamic> SenderEmployees { get; set; }

        /// <summary>
        /// ApprovalDetail represent a single instance of ApprovalDetail
        /// </summary>
        public ApprovalDetailModel ApprovalDetail { get; set; }
        public string LoggedInUserRole { get; set; }

    }
}
