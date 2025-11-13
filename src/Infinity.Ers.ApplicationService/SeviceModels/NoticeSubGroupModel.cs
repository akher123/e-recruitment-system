using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class NoticeSubGroupModel
    {
        public int NoticeSubGroupId { get; set; }
        public int NoticeGroupId { get; set; }
        public string NtcSgTitle { get; set; }
        public int OrderId { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<NoticeDetailModel> NoticeDetails { get; set; }
        public virtual NoticeGroupModel NoticeGroup { get; set; }
    }
}
