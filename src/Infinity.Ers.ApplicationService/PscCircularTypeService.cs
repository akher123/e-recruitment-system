using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public class PscCircularTypeService:IPscCircularTypeService
    {
        private readonly ErsBaseRepository<PscCircularType> _psCcircularTypeRepository;
        public PscCircularTypeService(ErsBaseRepository<PscCircularType> psCcircularTypeRepository)
        {
            _psCcircularTypeRepository = psCcircularTypeRepository;
        }

        public async Task<List<SelectModel>> GetCircularTypesSelectModel()
        {
            List<PscCircularType> circularTypes = await _psCcircularTypeRepository.Where(x => x.IsActive).ToListAsync();
            List<SelectModel> selectModels = circularTypes.ToList().Select(x => new SelectModel()
            {
                Text = x.Name + " [" + x.Code + "]",
                Value = x.CircularTypeId
            }).ToList();
            return selectModels;
        }
    }
}
