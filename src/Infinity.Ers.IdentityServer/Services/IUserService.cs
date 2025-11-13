
using Infinity.Ers.IdentityServer.Models;
using System;
using System.Collections.Generic;

namespace Infinity.Ers.IdentityServer.Services
{ 
    public interface IUserService
    {
        UserModel GetUser(string userId);

        User GetUserInfo(string userId);

        List<UserModel> GetUsers(int pageSize, int pageNumber, out int total);
        bool SaveUser(string userId, UserModel userModel);

        bool UpdateVarifiedUser(string userId, User userModel);

        bool DeleteUser(string userId);
        bool ChangePassword(string userName, string oldPassword, string newPassword);
        List<UserRoleModel> GetUserRoles(string userId);
        bool SaveUserRoles(string userId, UserRoleModel[] roles);
        string SaveApplicantUser(ApplicantModel applicant);
        bool IsEmailExists(string email);
        bool IsPhoneExists(string phone);
        bool IsUserExist(EducationBoardResult boardResult);
        EducationBoardResult GetBoardResult(string userId);
    }
}