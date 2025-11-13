using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Infinity.Ers.IdentityServer.Models
{
    public class UserViewModel
    {
        public UserModel User { get; set; }
        public List<UserModel> Users { get; set; }
        public List<UserRoleModel> UserRoles { get; set; }
        public List<SelectModel> Languages { get; set; }
        public string LoginUserId { get; set; }
    }
}