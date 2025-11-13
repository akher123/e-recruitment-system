using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;


namespace Infinity.Ers.Admin.Api.Models
{

    /// <summary>
    /// UpazillaViewModel is a container for Division list, District list,an Upazila and Division identification number
    /// </summary>
    public class UpazillaViewModel
    {
        /// <summary>
        ///List of Divission
        /// </summary>
        public List<SelectModel>Divissions{ get; set; }
        /// <summary>
        ///List of Districts
        /// </summary>
        public List<SelectModel> Districts { get; set; }
        /// <summary>
        ///an instance of Upazila
        /// </summary>
        public UpazillaModel Upazilla { get; set; }
        /// <summary>
        ///DivissionId which uniquely identifies a division
        /// </summary>
        public int DivissionId { get; set; }


    }
}
