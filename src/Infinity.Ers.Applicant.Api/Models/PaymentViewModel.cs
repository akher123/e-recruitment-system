using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// PaymentViewModel is a container that contains an instance of NonCadreUnpaidApplication, CadreUnpaidApplications,
    /// UnpaidNonCadreApplicaitonByApplicationId,UnpaidNonCadreApplicaitonByApplicationId and list of Payment Provider.
    /// </summary>
    public class PaymentViewModel
    {    /// <summary>
         /// NonCadreUnpaidApplications represents an instance of NonCadreUnpaidApplications
         /// </summary>
        public Object NonCadreUnpaidApplications { get; set; }
        /// <summary>
        /// CadreUnpaidApplications represents an instance of CadreUnpaidApplications
        /// </summary>
        public Object CadreUnpaidApplications { get; set; }
        /// <summary>
        /// UnpaidNonCadreApplicaitonByApplicationId represents an instance of UnpaidNonCadreApplicaitonByApplicationId
        /// </summary>
        public Object UnpaidNonCadreApplicaitonByApplicationId { get; set; }
        /// <summary>
        /// UnpaidCadreApplicaitonByApplicationId represents an instance of UnpaidCadreApplicaitonByApplicationId
        /// </summary>
        public Object UnpaidCadreApplicaitonByApplicationId { get; set; }
        /// <summary>
        /// PaymentProviderSelectModels represent list of Payment Provider.
        /// </summary>
        public List<SelectModel> PaymentProviderSelectModels { get; set; }
    }
}
