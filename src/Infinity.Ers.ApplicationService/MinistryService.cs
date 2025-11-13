
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;

namespace Infinity.Ers.ApplicationService
{
    public class MinistryService : IMinistryService
    {
        private readonly IErsBaseRepository<Ministry> ministryRepository;
        private readonly IActionLogService actionLogService;
        public MinistryService(IActionLogService actionLogService,IErsBaseRepository<Ministry> ministryRepository)
        {
            this.actionLogService = actionLogService;
            this.ministryRepository = ministryRepository;
        }

        public async Task<bool> DeleteMinistry(int ministryId)
        {
            if (ministryId < 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Ministry ministry = await ministryRepository.FindOneAsync(x => x.MinistryId == ministryId);
            if (ministry == null)
            {
                throw new InfinityNotFoundException("Ministry not found");
            }
            else
            {
                return await ministryRepository.DeleteAsync(ministry);
            }
        }

        public List<MinistryModel> GetMinistries(int ps, int pn, string qs, out int total)
        {
            IQueryable<Ministry> queryable = ministryRepository
             .FilterWithInclude(x => x.IsActive
             && ((x.Name.Contains(qs)
             || String.IsNullOrEmpty(qs))));
            total = queryable.Count();
            queryable = queryable.OrderBy(x => x.Name).Skip((pn - 1) * ps).Take(ps);
            List<MinistryModel> models = ObjectConverter<Ministry, MinistryModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }

        public async Task<MinistryModel> GetMinistry(int ministryId)
        {

            if (ministryId <= 0)
            {
                return new MinistryModel();
            }
            Ministry ministry = await ministryRepository.FindOneAsync(x => x.MinistryId == ministryId);
            if (ministry == null)
            {
                throw new InfinityNotFoundException("Ministry not found");
            }
            MinistryModel model = ObjectConverter<Ministry, MinistryModel>.Convert(ministry);
            return model;
        }

        public async Task<List<SelectModel>> GetMinistrySelectModels(int mType)
        {
            List<Ministry> ministries = await ministryRepository.Where(x => x.IsActive && x.MTypeId == mType).ToListAsync();
            List<SelectModel> sms = ministries.Select(x => new SelectModel()
            {
                Text = x.Name,
                Value = x.MinistryId
            }).ToList();

            return sms;
        }

        public async Task<MinistryModel> SaveMinistry(int ministryId, MinistryModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Ministry data missing");
            }
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login  User");
            }
            string logInUserId = ConfigurationResolver.Get().LoggedInUser.UserId;
            Ministry ministry = ObjectConverter<MinistryModel, Ministry>.Convert(model);
            if (ministryId > 0)
            {
                ministry = await ministryRepository.FindOneAsync(x => x.MinistryId == ministryId);
                if (ministry == null)
                {
                    throw new InfinityNotFoundException("Ministry not found !");
                }
                ministry.ModifiedBy = logInUserId;
                ministry.ModifiedDate = DateTime.Now;
            }
            else
            {
                ministry.IsActive = true;
                ministry.CreatedBy = logInUserId;
                ministry.CreatedDate = DateTime.Now;
            }
            ministry.Name = model.Name;
            ministry.Description = model.Description;

            await ministryRepository.SaveAsync(ministry);
            actionLogService.SaveActionLog(ministry);
            model.MinistryId = ministry.MinistryId;
            return model;
        }
    }
}

