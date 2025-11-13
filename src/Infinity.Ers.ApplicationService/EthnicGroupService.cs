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
    public class EthnicGroupService : IEthnicGroupService
    {
        private readonly ErsBaseRepository<EthnicGroup> _ethnicGroupRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public EthnicGroupService(IActionLogService actionLogService,ErsBaseRepository<EthnicGroup> ersBaseRepository)
        {
            _ethnicGroupRepository = ersBaseRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<EthnicGroupModel> GetEthnicGroups(int pageSize, int pageNumber,string searchText, out int total)
        {
            IQueryable<EthnicGroup> ethnicGroups = _ethnicGroupRepository
                .FilterWithInclude(x=>x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                ||(x.EthnicGroupCode.Contains(searchText)
                ||String.IsNullOrEmpty(searchText))));
            total = ethnicGroups.Count();
            ethnicGroups = ethnicGroups.OrderBy(x => x.EthnicGroupCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);

            List<EthnicGroupModel> models = ObjectConverter<EthnicGroup, EthnicGroupModel>.ConvertList(ethnicGroups.ToList()).ToList();
            return models;
        }
        public async Task<EthnicGroupModel> GetEthnicGroup(int ethnicGroupId)
        {
            if (ethnicGroupId <= 0)
            {
                return new EthnicGroupModel();
            }
            EthnicGroup ethnicGroup = await _ethnicGroupRepository.FindOneAsync(x => x.EthnicGroupId == ethnicGroupId);
            if (ethnicGroup == null)
            {
                throw new InfinityNotFoundException("Ethnic Group not Found!!");
            }
            EthnicGroupModel model = ObjectConverter<EthnicGroup, EthnicGroupModel>.Convert(ethnicGroup);
            return model;
        }
        public async Task<EthnicGroupModel> SaveEthnicGroup(int ethnicGroupId, EthnicGroupModel model)
        {
            bool isExist = await _ethnicGroupRepository.ExistsAsync(x => (x.EthnicGroupCode == model.EthnicGroupCode || x.Name == model.Name) && x.EthnicGroupId != model.EthnicGroupId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Ethnic group data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Ethnic Group data missing");
            }
            EthnicGroup ethnicGroup = ObjectConverter<EthnicGroupModel, EthnicGroup>.Convert(model);
            if (ethnicGroupId > 0)
            {
                ethnicGroup = await _ethnicGroupRepository.FindOneAsync(x => x.EthnicGroupId == ethnicGroupId);
                if (ethnicGroup == null)
                {
                    throw new InfinityNotFoundException("Ethnic Group not found!");
                }
                ethnicGroup.ModifiedBy = model.ModifiedBy;
                ethnicGroup.ModifiedDate = DateTime.Now;
                
            }
            else
            {
                ethnicGroup.CreatedBy = model.CreatedBy;
                ethnicGroup.CreatedDate = DateTime.Now;
                ethnicGroup.IsActive = true;
            }
            ethnicGroup.EthnicGroupCode = model.EthnicGroupCode;
            ethnicGroup.Name = model.Name;
            ethnicGroup.Description = model.Description;
            appCache.Remove(DataCashe.EthnicGroup_Get_Ethnic_Group_Select_Models);
            await _ethnicGroupRepository.SaveAsync(ethnicGroup);
            actionLogService.SaveActionLog(ethnicGroup);
            model.EthnicGroupId = ethnicGroup.EthnicGroupId;
            return model;
        }
        public async Task<bool> DeleteEthnicGroup(int ethnicGroupId)
        {
            if (ethnicGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            EthnicGroup ethnicGroup = await _ethnicGroupRepository.FindOneAsync(x => x.EthnicGroupId == ethnicGroupId);
            if (ethnicGroup == null)
            {
                throw new InfinityNotFoundException("Ethnic Group not found");
            }
            else
            {
                appCache.Remove(DataCashe.EthnicGroup_Get_Ethnic_Group_Select_Models);
                return await _ethnicGroupRepository.DeleteAsync(ethnicGroup);
            }
        }

        public async Task<List<SelectModel>> GetEthnicGroupSelectModels()
        {
            List<EthnicGroup> models = await appCache.GetOrAddAsync(DataCashe.EthnicGroup_Get_Ethnic_Group_Select_Models, ()=> _ethnicGroupRepository.AsQueryable().ToListAsync());
            return models.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.EthnicGroupCode),
                Value = x.EthnicGroupId
            }).ToList();
        }
    }
}
