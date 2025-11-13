using Infinity.Ers.ApplicationService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// FaqAnswerViewModel is a container that contains a single instance of FaqAnswer,list of Question
    /// </summary>
    public class FaqAnswerViewModel
    { /// <summary>
      /// FaqAnswer represents  a single instance of FaqAnswer
      /// </summary>
        public FaqAnswerModel FaqAnswer { get; set; }
        /// <summary>
        /// Questions represent list of Question
        /// </summary>
        public List<SelectModel> Questions { get; set; }
    }
}
