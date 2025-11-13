using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public class AdminDashboardService: IAdminDashboardService
    {
        private readonly ErsBaseRepository<Circular> _circularRepository;
        public AdminDashboardService(ErsBaseRepository<Circular> circularRepository)
        {
            _circularRepository = circularRepository;
        }

        public object GetCadreCircular()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetDashboardCadreCircularInformation"));
                return dataTable.ToJson();
            }
        }

        public object GetCadreCircularDetails(long circularId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format(@"exec [spCircularApplicationSummary] '{0}'", circularId));
                return dataTable.ToJson().First();
            }
        }

        public object GetNonCadreCircular()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetDashboardNonCadreCircularInforamtion"));
                return dataTable.ToJson();
            }
        }

        public object GetNonCadreCircularDetails(long circularDetailId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetDashboardNonCadreCircularDetailInformation '{0}' ", circularDetailId));
                return dataTable.ToJson().First();
            }
        }

        public object GetTotalRegisteredApplicants()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetTotalRegisterApplicants "));
                return dataTable.ToJson().First();
            }
        }


        public object GetNotifications()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }

            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetApprovalNotification '{0}'",userId));
                return dataTable.ToJson().First();
            }
        }

    }
}
