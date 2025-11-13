using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.IdentityServer.Models
{
    public class RoleModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int TotalUser { get; set; }
    }
}