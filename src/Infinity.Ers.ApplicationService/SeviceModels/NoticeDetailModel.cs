using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class NoticeDetailModel
    {
        public int NoticeId { get; set; }
        public int NoticeGroupId { get; set; }
        public int NoticeSubGroupId { get; set; }
        public string NoticeTitle { get; set; }
        public string FileName { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime ExpireDate { get; set; }
        public string Remarks { get; set; }
        public string PublishedBy { get; set; }
        public string PublishDate { get; set; }
        public string CreadedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string XStatus { get; set; }
        public bool IsActice { get; set; }

        public virtual NoticeGroupModel NoticeGroup { get; set; }
        public virtual NoticeSubGroupModel NoticeSubGroup { get; set; }
    }
}
