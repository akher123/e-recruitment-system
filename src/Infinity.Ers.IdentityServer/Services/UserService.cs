using Infinity.Ers.Configuration;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.IdentityServer.Data;
using Infinity.Ers.IdentityServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Infinity.Ers.IdentityServer.Services
{
    public class UserService : UserManager, IUserService
    {
        private readonly UserStore userStore;
        private readonly IRoleService roleService;
      
        public UserService(UserStore userStore, IRoleService roleService) : base(userStore)
        {
            this.userStore = userStore;
            this.roleService = roleService;
        }

        public UserModel GetUser(string userId)
        {
            //if (!ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.SuperAdmin))
            //{

            //}
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new UserModel();
            }
            User user = userStore.Users.FirstOrDefault(x => x.Id == userId);
            if (user == null)
            {
                throw new InfinityNotFoundException("User not found.");
            }
            return new UserModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CultureCode = user.CultureCode,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CompanyId = user.CompanyId,
            };
        }


        public User GetUserInfo(string userId)
        {
            //if (!ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.SuperAdmin))
            //{

            //}
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new User();
            }
            User user = userStore.Users.FirstOrDefault(x => x.Id == userId);
            if (user == null)
            {
                throw new InfinityNotFoundException("User not found.");
            }
            return new User
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CultureCode = user.CultureCode,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CompanyId = user.CompanyId,
            };
        }



        public List<UserModel> GetUsers(int pageSize, int pageNumber, out int total)
        {
           
            IQueryable<User> userQuery = userStore.Users.AsQueryable();
            total = userQuery.Count();
            List<string> roles = roleService.GetRoles().Where(x=>x.Name!=Roles.User).Select(x=>x.Id).ToList();
            userQuery = userQuery.Where(x => x.Roles.Any(z => roles.Contains(z.RoleId)));
            List<User> users = userQuery.OrderBy(x => x.UserName).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
          
            List<UserModel> userModels = users.Select(x => new UserModel
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                CultureCode = x.CultureCode,
                PhoneNumber = x.PhoneNumber,
                IsActive = x.IsActive,
                CompanyId = x.CompanyId,
            }).ToList();
            return userModels.OrderBy(x => x.Email).ToList();
        }

        public bool ChangePassword(string userName, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new InfinityArgumentMissingException("User Name missing");
            }

            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                throw new InfinityArgumentMissingException("Current Password missing");
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new InfinityArgumentMissingException("New Password missing");
            }

            var user = base.FindAsync(userName, oldPassword).Result;

            if (user == null)
            {
                throw new InfinityNotFoundException("Current Password is not correct.");
            }

            var result = base.ChangePasswordAsync(user.Id, oldPassword, newPassword).Result;

            if (!result.Succeeded)
            {
                throw new InfinityNotFoundException("Password is Not Updated");
            }
            return true;
        }


        public bool UpdateVarifiedUser(string userId, User userModel)
        {
            if (userModel == null)
            {
                throw new InfinityArgumentMissingException("User data missing");
            }

           
            if (!string.IsNullOrWhiteSpace(userId))
            {
                return base.UpdateAsync(userModel).Result.Succeeded;
            }

            return false;
        }


        public bool SaveUser(string userId, UserModel userModel)
        {
            if (userModel == null)
            {
                throw new InfinityArgumentMissingException("User data missing");
            }

            User user = new User
            {
                UserName = userModel.Email,

            };

            if (!string.IsNullOrWhiteSpace(userId))
            {
                user = userStore.Users.FirstOrDefault(x => x.Id == userId);
                }
            else
            {
                user.IsActive = true;
            }
            if (string.IsNullOrWhiteSpace(userId))
            {
                var userNameExist = base.FindByNameAsync(userModel.Email).Result;
                if (userNameExist != null)
                {
                    throw new InfinityNotFoundException("Email already exists. Please change your email.");
                }
            }
            user.Email = userModel.Email;
            user.CultureCode = userModel.CultureCode;
            user.FirstName = userModel.FirstName;
            user.LastName = userModel.LastName;
            user.PhoneNumber = userModel.PhoneNumber;
            user.PhoneNumberConfirmed = true;
            user.EmailConfirmed = true;
            user.TwoFactorEnabled = false;
            if (!string.IsNullOrWhiteSpace(userId))
            {
                return base.UpdateAsync(user).Result.Succeeded;
            }
            else
            {
                var userObj = base.CreateAsync(user, userModel.Password).Result.Succeeded;
                bool status=  base.AddToRolesAsync(user.Id, new string[] { Roles.Admin }.ToArray()).Result.Succeeded;
                return userObj;
            }
           
        }

        public bool DeleteUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InfinityArgumentMissingException("Invalide Requiest !!");
            }
            User user = userStore.Users.FirstOrDefault(x => x.Id == userId);

            if (user == null)
            {
                throw new InfinityNotFoundException("User not found.");
            }
            user.IsActive = false;
            if (DeleteUserRoles(user.Id))
            {
                return base.DeleteAsync(user).Result.Succeeded;
            }

            return false;
        }

        public bool DeleteUserRoles(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InfinityArgumentMissingException("Invalid user !");
            }

            string[] userRoles = base.GetRolesAsync(userId).Result.ToArray();
            if (userRoles.Any())
            {
                return base.RemoveFromRolesAsync(userId, userRoles).Result.Succeeded;
            }

            return true;
        }


        public bool SaveUserRoles(string userId, UserRoleModel[] roles)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InfinityArgumentMissingException("Invalid user !");
            }

            string[] roleNames = roles.Where(x => x.IsAssigned).Select(y => y.RoleName).ToArray();
            if (DeleteUserRoles(userId))
            {
                return base.AddToRolesAsync(userId, roleNames).Result.Succeeded;
            }
            return false;
        }

        public List<UserRoleModel> GetUserRoles(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new InfinityArgumentMissingException("Invalid user !");
            }
            List<Role> roles = roleService.GetRoles().Where(x=>x.Name!=Roles.User).ToList();
            List<string> userRoles = base.GetRolesAsync(userId).Result.ToList();
            return roles.Select(x => new UserRoleModel { RoleId = x.Id, RoleName = x.Name, IsAssigned = userRoles.Any(y => x.Name == y) }).ToList();
        }

        public string SaveApplicantUser(ApplicantModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("User data missing");
            }
            User user = new User();
            user.Email = model.Email;
            var userNameExist = base.FindByNameAsync(model.Email).Result;
            if (userNameExist != null)
            {
                throw new InfinityNotFoundException("Email already exists !");
            }

            //var userNameExist = base.FindByNameAsync(model.Email).Result;----Written by Ripon
            //if (userNameExist.Email.Equals(model.Email))
            //{
            //    throw new InfinityNotFoundException("Email already exists !");
            //}
            user.UserName = model.Email;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.CultureCode = "en-US";
            user.TwoFactorEnabled = IdentityConfig.IsEnableTwoFactor;
            user.IsActive = true;
            //Board Result
            user.EducationBoard = model.EducationBoard;
            user.EducationType = model.EducationType;
            user.PassingYear = model.PassingYear;
            user.RollNumber = model.RollNumber;
            user.RegistrationNumber = model.RegistrationNumber;
            user.DateOfBirth = model.DateOfBirth;
            user.IsVarified = model.IsVarified;
            var result = base.CreateAsync(user, model.Password);
            bool status = result.Result.Succeeded;

            if (!status)
            {
                throw new InfinityInvalidDataException(result.Result.Errors.First());
            }
            model.Id = user.Id;
            status =  base.AddToRolesAsync(user.Id,  new string[]{ Roles.User }.ToArray()).Result.Succeeded;
            return user.Id;
        }

        public bool IsEmailExists(string email)
        {
            var userNameExist = base.FindByEmailAsync(email).Result;
            return userNameExist != null;
        }

        public bool IsPhoneExists(string phone)
        {
           bool phoneExist= userStore.Users.FirstOrDefault(x => x.PhoneNumber == phone && x.PhoneNumberConfirmed)!=null;
            return phoneExist;
        }

        public bool IsUserExist(EducationBoardResult boardResult)
        {
            bool phoneExist = userStore.Users.FirstOrDefault(x => x.EducationBoard == boardResult.EducationBoard && x.RollNumber== boardResult.RollNumber&&x.RegistrationNumber== boardResult.RegistrationNumber&&x.PassingYear== boardResult.PassingYear ) != null;
            return phoneExist;
        }

        public EducationBoardResult GetBoardResult(string userId)
        {
            User user= userStore.Users.FirstOrDefault(x => x.Id == userId);
            EducationBoardResult boardResult = new EducationBoardResult()
            {
                EducationBoard = user.EducationBoard,
                EducationType = user.EducationType,
                DateOfBirth = user.DateOfBirth.ToString(),
                RollNumber = user.RollNumber,
                RegistrationNumber = user.RegistrationNumber,
                PassingYear = user.PassingYear
                
            };
            return boardResult;
        }
    }
}