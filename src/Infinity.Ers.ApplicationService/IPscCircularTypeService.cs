using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public interface IPscCircularTypeService
    {
        Task<List<SelectModel>> GetCircularTypesSelectModel();
    }
}
