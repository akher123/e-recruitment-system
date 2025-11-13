using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class NoticeGroupModel
    {
        public int NoticeGroupId { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public int OrderId { get; set; }
        public string Remarks { get; set; }
        public string CreadedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<NoticeDetailModel> NoticeDetails { get; set; }
        public virtual ICollection<NoticeSubGroupModel> NoticeSubGroups { get; set; }
    }
}
