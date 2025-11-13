using Infinity.Ers.Configuration;
using Infinity.Ers.Configuration.Models;
using Infinity.Ers.Data;
using Infinity.Ers.Data.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ActionLogService:IActionLogService 
    {
        private readonly ErsBaseRepository<ActionLog> _actionLogRepository;
        public ActionLogService(ErsBaseRepository<ActionLog> actionLogRepository)
        {
            _actionLogRepository = actionLogRepository;
        }

        public int SaveActionLog(object entity)
        {
            List<ActionLog> actionLogs = GetPropertyValues(entity);
           _actionLogRepository.BlukInsert(actionLogs);
            return 1;
        }


        private  List<ActionLog> GetPropertyValues(Object obj)
        {


            List<ActionLog> actionLogs = new List<ActionLog>();

            ILoggedInUser loggedUser=ConfigurationResolver.Get().LoggedInUser;
            IHttpRequiest requiest = ConfigurationResolver.Get().HttpRequiest;

            if (!obj.GetType().IsGenericType)
            {
                Type t = obj.GetType();

                PropertyInfo[] props = t.GetProperties();
                actionLogs = (from prop in props
                              where prop.GetIndexParameters().Length == 0 && !prop.PropertyType.IsGenericType
                              select new ActionLog()
                              {
                                  ActionLogId = Guid.NewGuid(),
                                  UserId = loggedUser.UserId,
                                  UserName = loggedUser.UserName,
                                  UserRole = String.Join(",", loggedUser.UserRoles),
                                  ActionTime = DateTime.Now,
                                  FieldDataName = prop.PropertyType.Name,
                                  FieldName = prop.Name,
                                  FiledValue = (prop.GetValue(obj) != null) ? prop.GetValue(obj).ToString() : "",
                                  ActionName = requiest.ActionName,
                                  ControllerName = requiest.ControllerName,
                                  BrowserName = requiest.BrowserName,
                                  BrowserVerssion = requiest.BrowserVerssion,
                                  HttpMethod = requiest.HttpMethod,
                                  IpAddress = requiest.IpAddress,
                              }).ToList();

            }
          
            return actionLogs;

        }
    }
}
