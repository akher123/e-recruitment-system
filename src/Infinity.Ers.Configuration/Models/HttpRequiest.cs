using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Configuration.Models
{
    public class HttpRequiest : IHttpRequiest
    {
        private string actionName;
        private string controllerName;
        private string httpMethod;
        private string ipAddress;
        private string browserName;
        private string browserVerssion;
        public HttpRequiest(string actionName, string controllerName, string httpMethod, string ipAddress, string browserName, string browserVerssion)
        {
            this.actionName = actionName;
            this.controllerName = controllerName;
            this.httpMethod = httpMethod;
            this.ipAddress = ipAddress;
            this.browserName = browserName;
            this.browserVerssion = browserVerssion;
        }
        public string ActionName
        {
            get
            {
                return actionName;
            }
        }
        public string ControllerName
        {
            get
            {
                return controllerName;
            }
        }
        public string HttpMethod
        {
            get { return httpMethod; }
        }
        public string IpAddress
        {
            get
            {
                return ipAddress;
            }
        }
        public string BrowserName
        {
            get
            {
                return browserName;
            }
        }
        public string BrowserVerssion
        {
            get
            {
                return browserVerssion;
            }
        }
    }
}
