using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class PaymentProviderModel
    {
        public int PaymentProviderId { get; set; }
        public string Name { get; set; }
        public string Instructions { get; set; }
        public int ProviderCode { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
