using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// NoticeViewModel is a container that contains a single instance of NoticeDetail,NoticeSubGroup and list of NoticeDetail
    /// </summary>
    public class NoticeViewModel
    {
        /// <summary>
        ///NoticeDetail represents  a single instance of NoticeDetail
        /// </summary>
        public NoticeDetailModel NoticeDetail { get; set; }
        /// <summary>
        ///NoticeDetails represents  a list of NoticeDetail
        /// </summary>
        public List<NoticeDetailModel> NoticeDetails { get; set; }
        /// <summary>
        ///NoticeSubGroup represents  a single instance of NoticeSubGroup
        /// </summary>
        public NoticeSubGroupModel NoticeSubGroup { get; set; }
    }
}
