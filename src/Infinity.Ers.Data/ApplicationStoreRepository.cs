using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Data
{
    public class ApplicationStoreRepository : ErsBaseRepository<ApplicationStore>, IApplicationStoreRepository
    {
        public ApplicationStoreRepository(ErsdbContext context) : base(context)
        {
        }
    

        public async Task<int> SaveWithHistoryAsync(ApplicationStore application)
        {
            using (context)
            {
                context.ApplicationStores.Add(application);
                await context.SaveChangesAsync();
                string sql = String.Format("exec spSaveHistryAppliantInfo '{0}','{1}'", application.ApplicantId, application.ApplicationId);
                return context.Database.ExecuteSqlCommand(sql);
            }

        }
    }
}
