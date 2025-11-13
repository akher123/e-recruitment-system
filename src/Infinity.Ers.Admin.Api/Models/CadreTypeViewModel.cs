using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    /// <summary>
    /// BasicSeatPlanViewModel is a container that contains list of CircularType and a single instance of CadreType
    /// </summary>
    public class CadreTypeViewModel
    { /// <summary>
      /// CircularTypes represent list of CircularType 
      /// </summary>
        public List<SelectModel> CircularTypes { get; set; }
        /// <summary>
        /// CadreType representsa single instance of CadreType
        /// </summary>
        public CadreTypeModel CadreType { get; set; }
    }
}
