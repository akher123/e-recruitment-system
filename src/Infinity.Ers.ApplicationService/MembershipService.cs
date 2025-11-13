using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.Configuration;

namespace Infinity.Ers.ApplicationService
{
    public class MembershipService : IMembershipService
    {

        private readonly ErsBaseRepository<Membership> _membershipRepository;
        private readonly ErsBaseRepository<Applicant> applicantRepository;
        private readonly IActionLogService actionLogService;
        public MembershipService(IActionLogService actionLogService,ErsBaseRepository<Membership> membershipRepository, ErsBaseRepository<Applicant> applicantRepository)
        {
            _membershipRepository = membershipRepository;
            this.applicantRepository = applicantRepository;
            this.actionLogService = actionLogService;
        }

        public async Task<bool> DeleteMembership(int membershipId)
        {
            if (membershipId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Membership membership = await _membershipRepository.FindOneAsync(x => x.MembershipId == membershipId);
            if (membership == null)
            {
                throw new InfinityNotFoundException("Membership not found!");
            }
            else
            {
                return await _membershipRepository.DeleteAsync(membership);
            }
        }

        public async Task<MembershipModel> GetMembership(int membershipId)
        {
            if (membershipId <= 0)
            {
                return new MembershipModel() { StartDate = DateTime.Now };
            }
            Membership membership = await _membershipRepository.FindOneAsync(x => x.MembershipId == membershipId);

            if (membership == null)
            {
                throw new InfinityNotFoundException("Membership not found!");
            }
            MembershipModel model = ObjectConverter<Membership, MembershipModel>.Convert(membership);
            return model;
        }

        public List<MembershipModel> GetMemberships()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            IQueryable<Membership> memberships = _membershipRepository.FilterWithInclude(x => x.ApplicantId == userId,"Organization");

            List<MembershipModel> models = ObjectConverter<Membership, MembershipModel>.ConvertList(memberships.ToList()).ToList();
            return models;
        }

        public async Task<MembershipModel> SaveMembership(int membershipId, MembershipModel model)
        {
            if (!IsApplicantExist())
            {
                throw new InfinityNotFoundException("Please add your Personal information first");
            }

            bool isExist = await _membershipRepository.ExistsAsync(x => (x.ApplicantId == model.ApplicantId && (x.OrganizationId == model.OrganizationId && x.MembershipNo == model.MembershipNo) && x.MembershipId != model.MembershipId));
            if (isExist)
            {
                throw new InfinityInvalidDataException("Membership data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Membership data missing!");
            }
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            Membership membership = ObjectConverter<MembershipModel, Membership>.Convert(model);

            if (membershipId > 0)
            {
                membership = await _membershipRepository.FindOneAsync(x => x.MembershipId == membershipId);
                if (membership == null)
                {
                    throw new InfinityNotFoundException("Membership not found!");
                }
       
                membership.OrganizationId = model.OrganizationId;
                membership.StartDate = model.StartDate;
                membership.Name = model.Name;
                membership.MembershipNo = model.MembershipNo;
                membership.Description = model.Description;
                membership.ModifiedDate = DateTime.Now;
                membership.ModifiedBy = ConfigurationResolver.Get().LoggedInUser.UserId;
            }
            else
            {

                membership.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                membership.CreatedDate = DateTime.Now;
                membership.IsActive = true;
             
            }
        
            await _membershipRepository.SaveAsync(membership);
            actionLogService.SaveActionLog(membership);
            model.MembershipId = membership.MembershipId;
            return model;
        }

        private bool IsApplicantExist()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                return applicantRepository.Exists(x => x.ApplicantId == userId);
            }
        }
    }
}
