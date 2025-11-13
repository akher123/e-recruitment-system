using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infinity.Ers.IdentityServer.Models
{
    public class UserRoleModel
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsAssigned { get; set; }
    }
}