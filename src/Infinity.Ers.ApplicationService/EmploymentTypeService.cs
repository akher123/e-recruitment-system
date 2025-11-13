using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class EmploymentTypeService : IEmploymentTypeService
    {
        private readonly ErsBaseRepository<EmploymentType> _employmentTypeRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public EmploymentTypeService(IActionLogService actionLogService,ErsBaseRepository<EmploymentType> employmentTypeRepository)
        {
            _employmentTypeRepository = employmentTypeRepository;
            this.appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<EmploymentTypeModel> GetEmploymentTypes(int pageSize, int pageNumber,string searchText, out int total)
        {
            IQueryable<EmploymentType> employmentTypes = _employmentTypeRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.EmploymentTypeCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = employmentTypes.Count();
            employmentTypes = employmentTypes.OrderBy(x => x.EmploymentTypeId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<EmploymentTypeModel> models = ObjectConverter<EmploymentType, EmploymentTypeModel>.ConvertList(employmentTypes.ToList()).ToList();
            return models;

        }


        public async Task<EmploymentTypeModel> GetEmploymentType(int employmentTypeId)
        {
            if (employmentTypeId <= 0)
            {
                return new EmploymentTypeModel();
            }
            EmploymentType employmentType = await _employmentTypeRepository.FindOneAsync(x => x.EmploymentTypeId == employmentTypeId);
            if (employmentType == null)
            {
                throw new InfinityNotFoundException("Employment Type not found!");
            }
            EmploymentTypeModel model = ObjectConverter<EmploymentType, EmploymentTypeModel>.Convert(employmentType);
            return model;
        }

        public async Task<EmploymentTypeModel> SaveEmploymentType(int employmentTypeId, EmploymentTypeModel model)
        {
            bool isExist = await _employmentTypeRepository.ExistsAsync(x => (x.EmploymentTypeCode == model.EmploymentTypeCode || x.Name == model.Name) && x.EmploymentTypeId != model.EmploymentTypeId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Employment type data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Employment Type data missing");
            }
            EmploymentType employmentType = ObjectConverter<EmploymentTypeModel, EmploymentType>.Convert(model);
            if (employmentTypeId > 0)
            {
                employmentType = await _employmentTypeRepository.FindOneAsync(x => x.EmploymentTypeId == employmentTypeId);
                if (employmentType == null)
                {
                    throw new InfinityNotFoundException("Employment Type not found!");
                }
                employmentType.ModifiedBy = model.ModifiedBy;
                employmentType.ModifiedBDate = DateTime.Now;
            }
            else
            {
                employmentType.CreatedBy = model.CreatedBy;
                employmentType.CreatedDate = DateTime.Now;
                employmentType.IsActive = true;
            }
            employmentType.EmploymentTypeCode = model.EmploymentTypeCode;
            employmentType.Name = model.Name;
            appCache.Remove(DataCashe.Employment_Employment_Type_Select_Models);
            await _employmentTypeRepository.SaveAsync(employmentType);
            actionLogService.SaveActionLog(employmentType);
            model.EmploymentTypeId = employmentType.EmploymentTypeId;
            return model;

        }

        public async Task<bool> DeleteEmploymentType(int employmentTypeId)
        {
            if (employmentTypeId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            EmploymentType employmentType = await _employmentTypeRepository.FindOneAsync(x => x.EmploymentTypeId == employmentTypeId);
            if (employmentType == null)
            {
                throw new InfinityNotFoundException("Employment Type not found!");
            }
            else
            {
                appCache.Remove(DataCashe.Employment_Employment_Type_Select_Models);
                return await _employmentTypeRepository.DeleteAsync(employmentType);
            };
        }

        public async Task<List<SelectModel>> GetEmploymentTypeSelectModels()
        {
            List<EmploymentType> employmentTypes = await appCache.GetOrAddAsync(DataCashe.Employment_Employment_Type_Select_Models, ()=> _employmentTypeRepository.Where(x => x.IsActive).ToListAsync());

            List<SelectModel> models = employmentTypes.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.EmploymentTypeCode),
                Value = x.EmploymentTypeId
            }).ToList();
            return models;
        }
    }
}
