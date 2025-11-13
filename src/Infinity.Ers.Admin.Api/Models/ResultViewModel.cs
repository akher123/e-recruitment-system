using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// ResultViewModel is a container that contains list of ExamCategory and  a single instance of Result
    /// </summary>
    public class ResultViewModel
    {
        /// <summary>
        ///ExamCategories represent list of ExamCategory 
        /// </summary>
        public List<SelectModel> ExamCategories { get; set; }
        /// <summary>
        ///Result represents a single instance of Result 
        /// </summary>
        public ResultModel Result { get; set; }
    }
}
