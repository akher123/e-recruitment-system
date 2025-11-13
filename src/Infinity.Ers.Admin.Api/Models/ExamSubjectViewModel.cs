using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// ExamSubjectViewModel is a container that contains a single instance of ExamSubject,list of ExamCategory and list of Examination
    /// </summary>
    public class ExamSubjectViewModel
    {
        /// <summary>
        /// ExamSubjectrepresents a single instance of ExamSubject
        /// </summary>
        public ExamSubjectModel ExamSubject { get; set; }
        /// <summary>
        /// ExamCategories represent list of ExamCategory
        /// </summary>
        public List<SelectModel> ExamCategories { get; set; }
        /// <summary>
        /// Examination represents a single instance of Examination
        /// </summary>
        public List<SelectModel> Examinations { get; set; }

    }
}
