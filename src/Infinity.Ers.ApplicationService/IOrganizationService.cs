using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IOrganizationService
    {
        List<OrganizationModel> GetOrganizations(int ps, int pn, string qs, out int total);
        Task<OrganizationModel> GetOrganization(int organizationId);
        Task<OrganizationModel> SaveOrganization(int v, OrganizationModel model);
        Task<bool> DeleteOrganization(int organizationId);
        Task<List<SelectModel>> GetOrganizationsSelectModel();
    }
}
