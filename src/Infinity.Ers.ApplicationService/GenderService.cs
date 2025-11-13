using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class GenderService : IGenderService
    {
        private readonly ErsBaseRepository<Gender> _genderRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public GenderService(IActionLogService actionLogService,ErsBaseRepository<Gender> genderRepository)
        {
            _genderRepository = genderRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public List<GenderModel> GetGenders(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Gender> genders = _genderRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText))
                || String.IsNullOrEmpty(searchText)
                || (x.GenderCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = genders.Count();
            genders = genders.OrderBy(x => x.GenderCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<GenderModel> models = ObjectConverter<Gender, GenderModel>.ConvertList(genders.ToList()).ToList();
            return models;
        }

        public async Task<GenderModel> GetGender(int genderId)
        {
            if (genderId <= 0)
            {
                return new GenderModel();
            }
            Gender gender = await _genderRepository.FindOneAsync(x => x.GenderId == genderId);

            if (gender == null)
            {
                throw new InfinityNotFoundException("Gender not found!");
            }
            GenderModel model = ObjectConverter<Gender, GenderModel>.Convert(gender);
            return model;
        }

        public async Task<GenderModel> SaveGender(int genderId, GenderModel model)
        {
            bool isExist = await _genderRepository.ExistsAsync(x => (x.GenderCode == model.GenderCode || x.Name == model.Name) && x.GenderId != model.GenderId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Gender data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Gender data missing!");
            }

            Gender gender = ObjectConverter<GenderModel, Gender>.Convert(model);

            if (genderId > 0)
            {
                gender = await _genderRepository.FindOneAsync(x => x.GenderId == genderId);
                if (gender == null)
                {
                    throw new InfinityNotFoundException("Gender not found!");
                }
                gender.ModifedDate = DateTime.Now;
                gender.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                gender.CreatedBy = model.CreatedBy;
                gender.CreatedDate = DateTime.Now;
                gender.IsActive = true;
            }
            gender.Name = model.Name;
            gender.Description = model.Description;
            gender.GenderCode = model.GenderCode;
            appCache.Remove(DataCashe.Gender_Get_Gender_Select_Models);
            await _genderRepository.SaveAsync(gender);
            actionLogService.SaveActionLog(gender);
            model.GenderId = gender.GenderId;
            return model;
        }

        public async Task<bool> DeleteGender(int genderId)
        {
            if (genderId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Gender gender = await _genderRepository.FindOneAsync(x => x.GenderId == genderId);
            if (gender == null)
            {
                throw new InfinityNotFoundException("Gender not found!");
            }
            else
            {
                appCache.Remove(DataCashe.Gender_Get_Gender_Select_Models);
                return await _genderRepository.DeleteAsync(gender);
            }
        }

        public async Task<List<SelectModel>> GetGenderSelectModels()
        {
            List<Gender> models = await appCache.GetOrAddAsync(DataCashe.Gender_Get_Gender_Select_Models, ()=> _genderRepository.AsQueryable().ToListAsync());
            return models.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.GenderCode),
                Value = x.GenderId
            }).ToList();
        }
    }
}
