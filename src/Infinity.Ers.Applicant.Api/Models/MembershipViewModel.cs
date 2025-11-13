using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// MembershipViewModel is a container that contains an instance of Membership and list of Organzation
    /// </summary>
    public class MembershipViewModel
    {
        /// <summary>
        /// Membership represents an instance of Membership
        /// </summary>
        public MembershipModel Membership { get;set;}
        /// <summary>
        /// Organzations represent list of Organzation
        /// </summary>
        public List<SelectModel> Organzations { get; set; }
    }
}
