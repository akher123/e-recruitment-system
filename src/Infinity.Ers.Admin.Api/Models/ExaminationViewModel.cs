using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// ExaminationViewModel is a container that contains a single instance of Examination,list of ExamCategory
    /// </summary>
    class ExaminationViewModel
    {   /// <summary>
        /// ExamCategories represent list of ExamCategory
        /// </summary>
        public List<SelectModel> ExamCategories { get; set; }
        /// <summary>
        /// Examination represents a single instance of Examination
        /// </summary>
        public ExaminationModel Examination { get; set; }
    }
}
