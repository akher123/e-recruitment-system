using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// ResumeViewModel is a container for an instance of Applicant,
    /// list of EducationQualification, list of Employment,list of Training,list of Membership and Applicant's age
    /// </summary>
    public class ResumeViewModel
    { /// <summary>
      /// Applicant represents an instance of Applicant,
      /// list of EducationQualification, list of Employment,list of Training,list of Membership and Applicant's age
      /// </summary>
        public ApplicantModel Applicant { get; set; }
        /// <summary>
        ///EducationQualifications represent list of EducationQualification, 
        /// </summary>
        public List<EducationQualificationModel> EducationQualifications { get; set; }
        /// <summary>
        ///Employments represent list of Employment
        /// </summary>
        public List<EmploymentModel> Employments { get; set; }
        /// <summary>
        ///Trainings represent list of Training
        /// </summary>
        public List<TrainingModel> Trainings { get; set; }
        /// <summary>
        ///Memberships represent list of Membership
        /// <summary>
        public List<MembershipModel> Memberships { get; internal set; }
        /// <summary>
        ///Age represents Applicant's age
        /// </summary>
        public string Age { get; set; }
    }
}
