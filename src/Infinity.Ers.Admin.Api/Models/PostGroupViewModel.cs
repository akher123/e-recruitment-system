using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// PostGroupViewModel is a container that contains a single instance of PostGroup and list of CadreType
    /// </summary>
    public class PostGroupViewModel
    {
        /// <summary>
        ///CadreTypes represent list of CadreType 
        /// </summary>
        public List<SelectModel> CadreTypes { get; set; }
        /// <summary>
        ///PostGroup represents a single instance of PostGroup 
        /// </summary>
        public PostGroupModel PostGroup { get; set; }
    }
}
