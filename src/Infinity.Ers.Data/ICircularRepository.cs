

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infinity.Ers.Data.DataModel;

namespace Infinity.Ers.Data
{
    public interface ICircularRepository : IErsBaseRepository<Circular>
    {
        Task<List<CadrePost>> GetCadrePostList(Guid userId, int cadreTypeId, int circularId);
        List<SelectModel> GetSelectProcessModel(string v);
    }
}
