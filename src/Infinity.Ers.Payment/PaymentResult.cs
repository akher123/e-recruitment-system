using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
    public class PaymentResult
    {
        public string PartnerCode { get; set; }
        public string PartnerAccountNo { get; set; }
        public string CustomerMobileNumber { get; set; }
        public string Status { get; set; }
        public string TransactionId { get; set; }
        public string StatusCode { get; set; }
        public string Description { get; set; }
        public string InvoiceNumber { get; set; }
        public double Amount { get; set; }
        public string CustomerId { get; set; }
    }
}
