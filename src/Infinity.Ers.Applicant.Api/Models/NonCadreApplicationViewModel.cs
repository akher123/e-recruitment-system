using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// NonCadreApplicationViewModel is a container that contains list of ExaminationCenters,an instance of  PostDetail and an instance of  Application
    /// </summary>
    public class NonCadreApplicationViewModel
    {
        /// <summary>
        /// ExaminationCenters represent a list of ExaminationCenters
        /// </summary>
        public List<SelectModel> ExaminationCenters { get; set; }
        /// <summary>
        /// PostDetail represents detail information about a Post
        /// </summary>
        public object PostDetail { get; set; }
        /// <summary>
        /// ApplicationStore represents an instance of application
        /// </summary>
        public ApplicationStoreModel Application { get; set; }
    }
}
