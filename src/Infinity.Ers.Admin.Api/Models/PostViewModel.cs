using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// PostViewModel is a container that contains list of PostGroups,PostSubGroup, Grade and a single instance of Post
    /// </summary>
    public class PostViewModel
    {  /// <summary>
       ///PostGroups represent list of PostGroup 
       /// </summary>
        public List<SelectModel>PostGroups{ get; set; }
        /// <summary>
        ///PostSubGroups represent list of PostSubGroup 
        /// </summary>
        public List<SelectModel> PostSubGroups { get; set; }
        /// <summary>
        ///Grades represent list of Grade 
        /// </summary>
        public List<SelectModel> Grades { get; set; }
        /// <summary>
        ///Post represents a single instance of Post 
        /// </summary>
        public PostModel Post { get; set; }
    }
}
