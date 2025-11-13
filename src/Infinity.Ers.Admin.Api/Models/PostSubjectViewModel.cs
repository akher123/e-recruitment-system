using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// PostSubjectViewModel is a container that contains a single instance of PostSubject,Post and list of PostSubject
    /// </summary>
    public class PostSubjectViewModel
    {
        /// <summary>
        ///PostSubject represents a single instance of PostSubject 
        /// </summary>
        public PostSubjectModel PostSubject { get; set; }
        /// <summary>
        ///PostSubjects represent list of PostSubject 
        /// </summary>
        public List<PostSubjectModel> PostSubjects { get; set; }
        /// <summary>
        ///Post represents a single instance of Post 
        /// </summary>
        public PostModel Post { get; set; }
    }
}
