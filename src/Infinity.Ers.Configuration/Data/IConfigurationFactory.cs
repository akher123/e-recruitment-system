using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Configuration.Data
{
    public interface IConfigurationFactory
    {
        CompanyConfiguration Get();
    }
}
