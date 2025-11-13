using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class DesignationService : IDesignationService
    {
        private readonly IErsBaseRepository<Designation> designationRepository;
        private readonly IActionLogService actionLogService;
        public DesignationService(IActionLogService actionLogService,IErsBaseRepository<Designation> designationRepository)
        {
            this.designationRepository = designationRepository;
            this.actionLogService = actionLogService;
        }
        public List<DesignationModel> GetDesignations(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Designation> designations = designationRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText)
                || String.IsNullOrEmpty(searchText))
                || (x.Code.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = designations.Count();
            designations = designations.OrderByDescending(x => x.Code).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<DesignationModel> models = ObjectConverter<Designation, DesignationModel>.ConvertList(designations.ToList()).ToList();
            return models;
        }

        public async Task<DesignationModel> GetDesignation(int designationId)
        {
            if (designationId <= 0)
            {
                return new DesignationModel()
                {
                    Code = GetNewCode()
                };
            }
            Designation designation = await designationRepository.FindOneAsync(x => x.DesignationId == designationId);
            if (designation == null)
            {
                throw new InfinityNotFoundException("Designation not found");
            }
            DesignationModel model = ObjectConverter<Designation, DesignationModel>.Convert(designation);
            return model;
        }

        public async Task<DesignationModel> SaveDesignation(int designationId, DesignationModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Designation data missing");
            }
            Designation designation = ObjectConverter<DesignationModel, Designation>.Convert(model);
            if (designationId > 0)
            {
                designation = await designationRepository.FindOneAsync(x => x.DesignationId == designationId);
                if (designation == null)
                {
                    throw new InfinityNotFoundException("Designation not found !");
                }

            }
            else
            {
                designation.Code = GetNewCode();
                designation.CreatedBy = ConfigurationResolver.Get().LoggedInUser.UserId.ToString();
                designation.CreatedDate = DateTime.Now;
                designation.IsActive = true;
            }
            designation.Code = model.Code.Trim();
            designation.Name = model.Name;
            designation.ModifiedBy = ConfigurationResolver.Get().LoggedInUser.UserId.ToString();
            designation.ModifiedDate = DateTime.Now;
            designation.Description = model.Description;
            await designationRepository.SaveAsync(designation);
            actionLogService.SaveActionLog(designation);
            model.DesignationId = designation.DesignationId;
            return model;
        }
        public async Task<bool> DeleteDesignation(int designationId)
        {
            if (designationId < 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Designation designation = await designationRepository.FindOneAsync(x => x.DesignationId == designationId);
            if (designation == null)
            {
                throw new InfinityNotFoundException("Designation not found");
            }
            else
            {
                return await designationRepository.DeleteAsync(designation);
            }
        }

        public async Task<List<SelectModel>> GetDesignationsSelectModel()
        {
            List<Designation> mdeles = await designationRepository.Where(x => x.IsActive).ToListAsync();
            List<SelectModel> sms = mdeles.Select(x => new SelectModel()
            {
                Text = x.Name,
                Value = x.DesignationId
            }).ToList();

            return sms;
        }
        private string GetNewCode()
        {
            string maxRefId = designationRepository.AsQueryable().ToList().Max(x => x.Code);
            maxRefId = maxRefId.PadingWith(3);
            return maxRefId;
        }
    }
}
