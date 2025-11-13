using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Infinity.Ers.Applicant.Api.Models
{
    /// <summary>
    /// ApplicantViewModel is a container that contains an applicant information, applicant's Gender,Disablity,FreedomFighter,country,Religion
    /// EthnicMinority, BloodGroup, MaritalType,Height, Weight,District,Present Upazila, Permanent Upazila information.
    /// </summary>
    public class ApplicantViewModel
    {
        /// <summary>
        ///Represents an Applicant
        /// </summary>
        public ApplicantModel Applicant { get; set; }
        /// <summary>
        ///Represents List of Gender
        /// </summary>
        public List<SelectModel> Genders { get; set; }
        /// <summary>
        ///Represents List of Disablity
        /// </summary>
        public List<SelectModel> Disablities { get; set; }
        /// <summary>
        ///Represents List of FreedomFighter types
        /// </summary>
        public List<SelectModel> FreedomFighters { get; set; }
        /// <summary>
        ///Represents List of Country
        /// </summary>
        public List<SelectModel> Countries { get; set; }
        /// <summary>
        ///Represents List of Religion
        /// </summary>
        public List<SelectModel> Religions { get; set; }
        /// <summary>
        ///Represents List of EthnicMinority
        /// </summary>
        public List<SelectModel> EthnicMinorities { get; set; }
        /// <summary>
        ///Represents List of BloodGroup
        /// </summary>
        public List<SelectModel> BloodGroups { get; set; }
        /// <summary>
        ///Represents List of MaritalType
        /// </summary>
        public List<CodeSelectModel> MaritalTypes { get; set; }
        /// <summary>
        ///Represents List of Height
        /// </summary>
        public List<SelectModel> Heights { get; set; }
        /// <summary>
        ///Represents List of Weight
        /// </summary>
        public List<SelectModel> Weights { get; set; }
        /// <summary>
        ///Represents List of ChestWidth
        /// </summary>
        public List<SelectModel> ChestWidths { get; set; }
        /// <summary>
        ///Represents List of District
        /// </summary>
        public List<SelectModel> Districts { get; set; }
        /// <summary>
        ///Represents List of Persent Upazila
        /// </summary>
        public List<CodeSelectModel> PerUpazilas { get; set; }
        /// <summary>
        ///Represents List of Permanent Upazila
        /// </summary>
        public List<CodeSelectModel> PreUpazilas { get; set; }

     
    }
}
