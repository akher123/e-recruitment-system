using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class OrganizationService : IOrganizationService
    {
        private readonly ErsBaseRepository<Organization> _organizationRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public OrganizationService(IActionLogService actionLogService,ErsBaseRepository<Organization> organizationRepository)
        {
            _organizationRepository = organizationRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }

        public async Task<bool> DeleteOrganization(int organizationId)
        {
            if (organizationId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Organization organization = await _organizationRepository.FindOneAsync(x => x.OrganizationId == organizationId);
            if (organization == null)
            {
                throw new InfinityNotFoundException("Organization not found!");
            }
            else
            {
                return await _organizationRepository.DeleteAsync(organization);
            }
        }

        public async Task<OrganizationModel> GetOrganization(int organizationId)
        {
            if (organizationId <= 0)
            {
                return new OrganizationModel();
            }
            Organization organization = await _organizationRepository.FindOneAsync(x => x.OrganizationId == organizationId);

            if (organization == null)
            {
                throw new InfinityNotFoundException("Organization not found!");
            }
            OrganizationModel model = ObjectConverter<Organization, OrganizationModel>.Convert(organization);
            return model;
        }

        public List<OrganizationModel> GetOrganizations(int ps, int pn, string qs, out int total)
        { 
            IQueryable<Organization> organizations = _organizationRepository
                .FilterWithInclude(x => x.IsActive
                && (x.OrgName.Contains(qs)
                || String.IsNullOrEmpty(qs)
                || (x.OrgCode.Contains(qs)
                || String.IsNullOrEmpty(qs))));
            total = organizations.Count();
            organizations = organizations.OrderBy(x => x.OrgCode).Skip((pn - 1) * ps).Take(ps);
            List<OrganizationModel> models = ObjectConverter<Organization, OrganizationModel>.ConvertList(organizations.ToList()).ToList();
            return models;
        }

    
        public async Task<OrganizationModel> SaveOrganization(int organizationId, OrganizationModel model)
        {

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Organization data missing!");
            }

            Organization organization = ObjectConverter<OrganizationModel, Organization>.Convert(model);

            if (organizationId > 0)
            {
                organization = await _organizationRepository.FindOneAsync(x => x.OrganizationId == organizationId);
                if (organization == null)
                {
                    throw new InfinityNotFoundException("Organization not found!");
                }
                organization.ModifiedDate = DateTime.Now;
                organization.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                organization.CreatedBy = model.CreatedBy;
                organization.CreatedDate = DateTime.Now;
                organization.IsActive = true;
            }
            organization.OrgName = model.OrgName;
            organization.OrgCode = model.OrgCode;
            organization.Address = model.Address;
            organization.Email = model.Email;
            organization.Telephone = model.Telephone;
            organization.WebSite = model.WebSite;
            organization.Mobile = model.Mobile;
            appCache.Remove(DataCashe.Organization_Get_Organization_Select_Models);
            await _organizationRepository.SaveAsync(organization);
            actionLogService.SaveActionLog(organization);
            model.OrganizationId = organization.OrganizationId;
            return model;
        }

        public async Task<List<SelectModel>> GetOrganizationsSelectModel()
        {
            IQueryable<Organization> queryable =  _organizationRepository.Where(x=>x.IsActive);
            List<Organization> organizations = await appCache.GetOrAddAsync(DataCashe.Organization_Get_Organization_Select_Models, () => queryable.ToListAsync());
            List<SelectModel> organizationSelectModels = organizations.Select(x=>new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.OrgName, x.OrgCode),
                Value = x.OrganizationId
            }).ToList();

            return organizationSelectModels;
        }

    }
}
