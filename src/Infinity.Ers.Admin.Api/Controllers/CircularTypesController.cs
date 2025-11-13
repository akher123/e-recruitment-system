using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Controllers
{
    public class CircularTypesController:BaseController
    {
        private readonly IPscCircularTypeService _pscCircularTypeService;
        public CircularTypesController(IPscCircularTypeService pscCircularTypeService)
        {
            _pscCircularTypeService = pscCircularTypeService;
        }


    }
}
