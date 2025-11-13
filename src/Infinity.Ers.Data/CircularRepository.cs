
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.Data.DataModel;

namespace Infinity.Ers.Data
{
    public class CircularRepository : ErsBaseRepository<Circular>, ICircularRepository
    {
        public CircularRepository(ErsdbContext context) : base(context)
        {
        }

        public Task<List<CadrePost>> GetCadrePostList(Guid userId, int cadreTypeId, int circularId)
        {
            return context.Database.SqlQuery<CadrePost>(String.Format("exec spGetCadrePostList '{0}','{1}','{2}'", userId, cadreTypeId, circularId)).ToListAsync();

        }

        public List<SelectModel> GetSelectProcessModel(string roles)
        {
            String sqlQuery =String.Format(@"select distinct  0 as  ProcessId, Permission.ProcessCode as Code,Process.Name from Permission 
                          inner join Process on Permission.ProcessCode=Process.Code
                          where Permission.[Role] in ('{0}')", roles);
            List<Process> processList= context.Database.SqlQuery<Process>(sqlQuery).ToList();
            if (processList.Any())
            {
                return processList.Select(x => new SelectModel
                {
                    Text = x.Name,
                    Value = x.Code
                }).ToList();
            }
            else
            {
                return new List<SelectModel>();
            }
         

        }
    }
}
