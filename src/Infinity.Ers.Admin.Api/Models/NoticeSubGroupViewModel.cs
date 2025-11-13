using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// NoticeSubGroupViewModel is a container that contains a single instance of NoticeSubGroup,list of NoticeGroup
    /// </summary>
    public class NoticeSubGroupViewModel
    {
        /// <summary>
        /// NoticeSubGroup represents  a single instance of NoticeSubGroup
        /// </summary>
        public NoticeSubGroupModel NoticeSubGroup { get; set; }
        /// <summary>
        /// NoticeGroups represent list of NoticeGroup
        /// </summary>
        public List<SelectModel> NoticeGroups { get; set; }
    }
}
