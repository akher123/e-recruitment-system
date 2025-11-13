using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class SureCashResponseModel
    {
        public string partnerCode { get; set; }
        public string partnerAccountNo { get; set; }
        public string customerMobileNumber { get; set; }
        public string status { get; set; }
        public string transactionId { get; set; }
        public string statusCode { get; set; }
        public string description { get; set; }
        public string invoiceNumber { get; set; }
        public double amount { get; set; }
        public string customerId { get; set; }
    }
}
