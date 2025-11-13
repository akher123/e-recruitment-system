using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Data
{
    public interface IApplicationStoreRepository : IErsBaseRepository<ApplicationStore>
    {
        Task<int> SaveWithHistoryAsync(ApplicationStore application);
    }
}
