using System;

namespace Infinity.Ers.Configuration.Models
{
    public class LoggedInUser : ILoggedInUser
    {
        private string userId;
        private string userName;
        
        private string[] userRoles;
        private string[] roleIds;
        public LoggedInUser(string userId,string userName, string[] roleIds, string[] userRoles)
        {
            this.userId = userId;
            this.userRoles = userRoles;
            this.roleIds = roleIds;
            this.userName = userName;
        }
       
        public string UserId
        {
            get
            {
                return userId;
            }
        }
        public string UserName
        {
            get
            {
                return userName;
            }
        }


        public string[] UserRoles
        {
            get
            {
                return userRoles;
            }
        }

        public string[] RoleIds
        {
            get
            {
                return roleIds;
            }
        }
    }
}
