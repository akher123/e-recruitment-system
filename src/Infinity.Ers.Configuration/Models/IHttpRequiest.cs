using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Configuration.Models
{
   public interface IHttpRequiest
    {
         string ActionName { get;  }
         string ControllerName { get;  }
         string HttpMethod { get;  }
         string IpAddress { get; }
         string BrowserName { get; }
         string BrowserVerssion { get; }
    }
}
