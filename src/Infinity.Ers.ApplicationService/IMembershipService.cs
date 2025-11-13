using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.Data;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IMembershipService
    {
        List<MembershipModel> GetMemberships();
        Task<MembershipModel> GetMembership(int membershipId);
        Task<MembershipModel> SaveMembership(int v, MembershipModel model);
        Task<bool> DeleteMembership(int membershipId);
    }
}
