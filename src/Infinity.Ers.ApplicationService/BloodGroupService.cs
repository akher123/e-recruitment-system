using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
   public class BloodGroupService : IBloodGroupService
    {
        private readonly ErsBaseRepository<BloodGroup> _bloodGroupRepository;
        private readonly IActionLogService _actionLogService;
        private readonly IAppCache appCache;
        public BloodGroupService(ErsBaseRepository<BloodGroup> bloodGroupRepository, IActionLogService actionLogService)
        {
            _bloodGroupRepository = bloodGroupRepository;
            _actionLogService = actionLogService;
            appCache = new CachingService() ;

        }

        public List<BloodGroupModel> GetBloodGroups(int ps, int pn, string searchText, out int total)
        {
            IQueryable<BloodGroup> bloodGroups = _bloodGroupRepository
              .FilterWithInclude(x => x.IsActive
              && ((x.BgName.Contains(searchText)
              || String.IsNullOrEmpty(searchText))
              || (x.BgCode.Contains(searchText)
              || String.IsNullOrEmpty(searchText))));
            total = bloodGroups.Count();
            bloodGroups = bloodGroups.OrderBy(x => x.BgCode).Skip((pn - 1) * ps).Take(ps);

            List<BloodGroupModel> models = ObjectConverter<BloodGroup, BloodGroupModel>.ConvertList(bloodGroups.ToList()).ToList();
            return models;
        }
        public async Task<BloodGroupModel> GetBloodGroup(int bloodGroupId)
        {
            if (bloodGroupId <= 0)
            {
                return new BloodGroupModel();
            }
            BloodGroup bloodGroup = await _bloodGroupRepository.FindOneAsync(x => x.BloodGroupId == bloodGroupId);
            if (bloodGroup == null)
            {
                throw new InfinityNotFoundException("Blood Group not Found!!");
            }
            BloodGroupModel model = ObjectConverter<BloodGroup, BloodGroupModel>.Convert(bloodGroup);
            return model;
        }
        public async Task<BloodGroupModel> SaveBloodGroup(int bloodGroupId, BloodGroupModel model)
        {
            bool isExist = await _bloodGroupRepository.ExistsAsync(x => (x.BgCode == model.BgCode||x.BgName==model.BgName) && x.BloodGroupId!=model.BloodGroupId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Blood Group data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Blood Group data missing");
            }
            BloodGroup bloodGroup = ObjectConverter<BloodGroupModel, BloodGroup>.Convert(model);
            if (bloodGroupId > 0)
            {
                bloodGroup = await _bloodGroupRepository.FindOneAsync(x => x.BloodGroupId == bloodGroupId);
                if (bloodGroup == null)
                {
                    throw new InfinityNotFoundException("Blood Group not found!");
                }
                bloodGroup.ModifiedBy = model.ModifiedBy;
                bloodGroup.ModifiedDate = DateTime.Now;
            }
            else
            {
                bloodGroup.CreatedBy = model.CreatedBy;
                bloodGroup.CreatedDate = DateTime.Now;
            }
            bloodGroup.BgCode = model.BgCode;
            bloodGroup.BgName = model.BgName;
            bloodGroup.IsActive = true;
            appCache.Remove(DataCashe.Blood_Get_Blood_Group_Select_Model);
             await _bloodGroupRepository.SaveAsync(bloodGroup);
            _actionLogService.SaveActionLog(bloodGroup);
            return model;
        }
        public async Task<bool> DeleteBloodGroup(int bloodGroupId)
        {
            if (bloodGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            BloodGroup bloodGroup = await _bloodGroupRepository.FindOneAsync(x => x.BloodGroupId == bloodGroupId);
            if (bloodGroup == null)
            {
                throw new InfinityNotFoundException("Blood Group not found");
            }
            else
            {
                appCache.Remove(DataCashe.Blood_Get_Blood_Group_Select_Model);
                return await _bloodGroupRepository.DeleteAsync(bloodGroup);
            }
        }

        public async Task< List<SelectModel>> GetBloodGroupSelectModels()
        {
            IQueryable<BloodGroup> queryable = _bloodGroupRepository.Where(x => x.IsActive);
            List<BloodGroup> bloodGroups = await appCache.GetOrAddAsync(DataCashe.Blood_Get_Blood_Group_Select_Model, ()=> queryable.ToListAsync());
            List<SelectModel> postsModels = bloodGroups.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.BgName, x.BgCode),
                Value = x.BloodGroupId
            }).ToList();
            return postsModels;
        }
    }
}
