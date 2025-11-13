using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class MaritalTypeService: IMaritalTypeService
    {
        private readonly ErsBaseRepository<MaritalType> maritalTypeRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public MaritalTypeService(IActionLogService actionLogService,ErsBaseRepository<MaritalType> maritalTypeRepository)
        {
            this.maritalTypeRepository = maritalTypeRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }
        public List<MaritalTypeModel> GetMaritalTypes(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<MaritalType> maritalTypes = maritalTypeRepository
                .FilterWithInclude(x => x.IsActive
               && ((x.Name.Contains(searchText)
               || String.IsNullOrEmpty(searchText))
               || (x.MaritalTypeCode.Contains(searchText)
               || String.IsNullOrEmpty(searchText))));
            total = maritalTypes.Count();
            maritalTypes = maritalTypes.OrderBy(x => x.MaritalTypeCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);

            List<MaritalTypeModel> models = ObjectConverter<MaritalType, MaritalTypeModel>.ConvertList(maritalTypes.ToList()).ToList();
            return models;
        }

        public async Task<MaritalTypeModel> GetMaritalType(int maritalTypeId)
        {
            if (maritalTypeId <= 0)
            {
                return new MaritalTypeModel();
            }
            MaritalType maritalType = await maritalTypeRepository.FindOneAsync(x => x.MaritalTypeId == maritalTypeId);
            if (maritalType == null)
            {
                throw new InfinityNotFoundException("Exam Type not found");
            }
            MaritalTypeModel model = ObjectConverter<MaritalType, MaritalTypeModel>.Convert(maritalType);
            return model;
        }


        public async Task<MaritalTypeModel> SaveMaritalType(int maritalTypeId, MaritalTypeModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Marital Type data missing");
            }
            MaritalType maritalType = ObjectConverter<MaritalTypeModel, MaritalType>.Convert(model);
            if (maritalTypeId > 0)
            {
                maritalType = await maritalTypeRepository.FindOneAsync(x => x.MaritalTypeId == maritalTypeId);
                if (maritalType == null)
                {
                    throw new InfinityNotFoundException("Exam Type not found !");
                }
                maritalType.ModifiedDate = DateTime.Now;
                maritalType.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                maritalType.CreatedDate = DateTime.Now;
                maritalType.CreatedBy = model.CreatedBy;
                maritalType.IsActive = true;
            }
            maritalType.MaritalTypeCode = model.MaritalTypeCode;
            maritalType.Name = model.Name;
            maritalType.Description = model.Description;
            appCache.Remove(DataCashe.Marital_Type_Get_Marital_Type_Select_Model);
            await maritalTypeRepository.SaveAsync(maritalType);
            actionLogService.SaveActionLog(maritalType);
            model.MaritalTypeId = maritalType.MaritalTypeId;
            return model;
        }
        public async Task<bool> DeleteMaritalType(int maritalTypeId)
        {

            if (maritalTypeId < 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            MaritalType maritalType = await maritalTypeRepository.FindOneAsync(x => x.MaritalTypeId == maritalTypeId);
            if (maritalType == null)
            {
                throw new InfinityNotFoundException("Marital Type not found");
            }
            else
            {
                appCache.Remove(DataCashe.Marital_Type_Get_Marital_Type_Select_Model);
                return await maritalTypeRepository.DeleteAsync(maritalType);
            }
        }

        public async Task<List<CodeSelectModel>> GetMaritalTypeSelectModels()
        {
            IQueryable<MaritalType> queryable = maritalTypeRepository.Where(x => x.IsActive);
            List<MaritalType> maritalTypes =await appCache.GetOrAddAsync(DataCashe.Marital_Type_Get_Marital_Type_Select_Model,()=>queryable.ToListAsync());
            return maritalTypes.Select(x => new CodeSelectModel()
            {
                Text = x.Name + " [" + x.MaritalTypeCode + "]",
                Value = x.MaritalTypeId,
                Code= x.MaritalTypeCode
            }).ToList();
        }
    }
}
