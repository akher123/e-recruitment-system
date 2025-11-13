using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// EducationalQualificationViewModel is a container that contains an instance of EducationQualification, 
    /// an instance of ExamCategory, List of ExamCategory,List of Examination,List of Board,List of Examination,List of Subject,
    /// List of Result,List of Passing Year and List of CourseDuration
    /// </summary>
    public class EducationalQualificationViewModel
    {
        /// <summary>
        /// EducationQualification is an instance of an EducationQualification example S.S.C
        /// </summary>
        public EducationQualificationModel EducationQualification { get; set; }
        /// <summary>
        /// ExamCategory is an instance of an ExamCategory example S.S.C Equivalent
        /// </summary>
        public ExamCategoryModel ExamCategory { get; set; }
        /// <summary>
        /// ExamCategories represent list of ExamCategory
        /// </summary>
        public List<SelectModel> ExamCategories { get; set; }
        /// <summary>
        /// Examinations represent list of Examination
        /// </summary>
        public List<SelectModel> Examinations { get; set; }
        /// <summary>
        /// Boards represent list of Board
        /// </summary>
        public List<SelectModel> Boards { get; set; }
        /// <summary>
        /// Subjects represent list of Subject
        /// </summary>
        public List<SelectModel> Subjects { get; set; }
        /// <summary>
        /// Subjects represent list of Result
        /// </summary>
        public List<CodeSelectModel> Results { get;  set; }
        /// <summary>
        /// Years represent list of Passing year
        /// </summary>
        public List<SelectModel> Years { get; set; }
        /// <summary>
        /// CourseDurations represent list of Course Duration
        /// </summary>
        public List<SelectModel> CourseDurations { get; set; }
        
    }
}
