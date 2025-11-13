using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// AdminDashBoardViewModel is a container that contains cadre circulars, cadre circular details, non-cadre circular
    /// non-cadre circular detail, total register applicants, total number of notification.
    /// </summary>
    public class AdminDashBoardViewModel
    { /// <summary>
      /// CadreCirculars represent cadre-circular related information
      /// </summary>
        public Object CadreCirculars { get; set; }
        /// <summary>
        /// CadreCircularDetails represent cadre circular detail related information
        /// </summary>
        public Object CadreCircularDetails { get; set; }
        /// <summary>
        /// NonCadreCirculars represent non-cadre circular related information
        /// </summary>
        public Object NonCadreCirculars { get; set; }
        /// <summary>
        /// NonCadreCircularDetails represent non-cadre circular detail related information
        /// </summary>
        public Object NonCadreCircularDetails { get; set; }
        /// <summary>
        /// TotalRegisteredApplicants represent total number of  registered admin 
        /// </summary>
        public Object TotalRegisteredApplicants { get; set; }
        /// <summary>
        /// Notification represent notification for admin
        /// </summary>
        public Object Notification { get; set; }
    }
}
