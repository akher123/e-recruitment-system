using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IBloodGroupService
    {
        List<BloodGroupModel> GetBloodGroups(int ps, int pn, string qs, out int total);
        Task<BloodGroupModel> GetBloodGroup(int bloodGroupId);
        Task<BloodGroupModel> SaveBloodGroup(int bloodGroupId, BloodGroupModel model);
        Task<bool> DeleteBloodGroup(int bloodGroupId);
        Task<List<SelectModel>> GetBloodGroupSelectModels();
    }
}
