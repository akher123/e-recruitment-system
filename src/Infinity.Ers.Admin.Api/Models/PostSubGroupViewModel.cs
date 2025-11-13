using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// PostSubGroupViewModel is a container that contains list of PostGroup and a single instance of PostSubGroup
    /// </summary>
    public class PostSubGroupViewModel
    {
        /// <summary>
        ///PostGroups represent list of PostGroup 
        /// </summary>
        public List<SelectModel> PostGroups { get; set; }
        /// <summary>
        ///PostSubGroup represents a single instance of PostSubGroup 
        /// </summary>
        public PostSubGroupModel PostSubGroup { get; set; }
    }
}
