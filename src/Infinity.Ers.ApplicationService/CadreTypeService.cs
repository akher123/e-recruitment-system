using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class CadreTypeService : ICadreTypeService
    {
        private readonly ErsBaseRepository<CadreType> _circularTypeRepository;
        private readonly IActionLogService actionLogService;
        public CadreTypeService(IActionLogService actionLogService,ErsBaseRepository<CadreType> circularTypeRepository)
        {
            _circularTypeRepository = circularTypeRepository;
            this.actionLogService = actionLogService;
        }


        public List<CadreTypeModel> GetCadreTypes()
        {
            IQueryable<CadreType> cadreTypes = _circularTypeRepository.Where(x => x.IsActive);
            cadreTypes = cadreTypes.OrderBy(x => x.Code);
            List<CadreTypeModel> models = ObjectConverter<CadreType, CadreTypeModel>.ConvertList(cadreTypes.ToList()).ToList();
            return models;
        }

        public async Task<CadreTypeModel> GetCadreType(int cadreTypeId)
        {
            if (cadreTypeId <= 0)
            {
                return new CadreTypeModel();
            }
            CadreType cadreType = await _circularTypeRepository.FindOneAsync(x => x.CadreTypeId == cadreTypeId);

            if (cadreType == null)
            {
                throw new InfinityNotFoundException("CadreType not found!");
            }
            CadreTypeModel model = ObjectConverter<CadreType, CadreTypeModel>.Convert(cadreType);
            return model;
        }

        public async Task<CadreTypeModel> SaveCadreType(int cadreTypeId, CadreTypeModel model)
        {
            bool isExist = await _circularTypeRepository.ExistsAsync(x => (x.Code == model.Code || x.Name == model.Name) && x.CadreTypeId != model.CadreTypeId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Cadre type data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("CadreType data missing!");
            }

            CadreType cadreType = ObjectConverter<CadreTypeModel, CadreType>.Convert(model);

            if (cadreTypeId > 0)
            {
                cadreType = await _circularTypeRepository.FindOneAsync(x => x.CadreTypeId == cadreTypeId);
                if (cadreType == null)
                {
                    throw new InfinityNotFoundException("CadreType not found!");
                }
                cadreType.ModifiedDate = DateTime.Now;
                cadreType.ModifiedBy = model.ModifiedBy;
            }
            else
            {

                cadreType.CreatedBy = model.CreatedBy;
                cadreType.CreatedDate = DateTime.Now;
                cadreType.IsActive = true;
            }
            cadreType.Name = model.Name;
            cadreType.CircularTypeId = model.CircularTypeId;
            cadreType.Code = model.Code;
            cadreType.Description = model.Description;
            await _circularTypeRepository.SaveAsync(cadreType);
            actionLogService.SaveActionLog(cadreType);
            model.CadreTypeId = cadreType.CadreTypeId;
            return model;
        }

        public async Task<bool> DeleteCadreType(int cadreTypeId)
        {
            if (cadreTypeId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            CadreType cadreType = await _circularTypeRepository.FindOneAsync(x => x.CadreTypeId == cadreTypeId);
            if (cadreType == null)
            {
                throw new InfinityNotFoundException("CadreType not found!");
            }
            else
            {
                return await _circularTypeRepository.DeleteAsync(cadreType);
            }
        }

        public async Task<List<SelectModel>> GetCadreTypesSelectModel()
        {
            List<CadreType> cadreTypes = await _circularTypeRepository.Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync();
            List<SelectModel> selectModels = cadreTypes.ToList().Select(x => new SelectModel()
            {
                Text = x.Name + " [" + x.Code + "]",
                Value = x.CadreTypeId
            }).ToList();

            return selectModels;
        }

        public async Task<List<SelectModel>> GetCadreListSelectModel()
        {
            List<CadreType> cadreTypes = await _circularTypeRepository.Where(x => x.IsActive && x.CircularTypeId == 1).OrderBy(x => x.Code).ToListAsync();
            List<SelectModel> selectModels = cadreTypes.ToList().Select(x => new SelectModel()
            {
                Text = x.Name + " [" + x.Code + "]",
                Value = x.CadreTypeId
            }).ToList();

            return selectModels;
        }
    }
}
