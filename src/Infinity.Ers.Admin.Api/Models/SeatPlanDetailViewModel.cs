using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// SeatPlanDetailViewModel is a container that contains a single instance of BasicSeatPlan object,SeatPlanDetailModel and  list of SeatPlanDetailModel,
    /// Division,Upazilaand ExamInstitutes
    /// </summary>
    public class SeatPlanDetailViewModel
    {
        /// <summary>
        ///BasicSeatPlan represents a single instance of BasicSeatPlan object
        /// </summary>
        public BasicSeatPlanModel BasicSeatPlan { get; set; }
        /// <summary>
        ///SeatPlanDetails represent list of SeatPlanDetailModel 
        /// </summary>
        public List<SeatPlanDetailModel> SeatPlanDetails { get; set; }
        /// <summary>
        ///SeatPlanDetails represents a single instance of SeatPlanDetail 
        /// </summary>
        public SeatPlanDetailModel SeatPlanDetail { get; set; }
        /// <summary>
        ///Divisions represent list of Division 
        /// </summary>
        public List<SelectModel> Divisions { get; set; }
        /// <summary>
        ///Districts represent list of District 
        /// </summary>
        public List<SelectModel> Districts { get; set; }
        /// <summary>
        ///Upazilas represent list of Upazila
        /// </summary>
        public List<CodeSelectModel> Upazilas { get; set; }
        /// <summary>
        ///ExamInstitutes represent list of ExamInstitute
        /// </summary>
        public List<CodeSelectModel> ExamInstitutes { get; set; }
    }
}
