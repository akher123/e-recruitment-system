using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ApprovalDetailService : IApprovalDetailService
    {
        private readonly IErsBaseRepository<ApprovalDetail> _approvalDetailRepository;
        private readonly ICircularRepository _circularRepository;
        private readonly IErsBaseRepository<Process> _processRepository;
        private readonly IActionLogService actionLogService;
        public ApprovalDetailService(IActionLogService actionLogService, IErsBaseRepository<Process> processRepository, ICircularRepository circularRepository, IErsBaseRepository<ApprovalDetail> approvalDetailRepository)
        {
            _approvalDetailRepository = approvalDetailRepository;
            _circularRepository = circularRepository;
            _processRepository = processRepository;
            this.actionLogService = actionLogService;
        }

        public List<CircularModel> GetProcssCirculars(int circularType)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                List<Circular> circulars = _circularRepository.Where(x => x.CircularType == circularType && (x.SenderId==userId|| x.ReceiverId==userId)).ToList();
                List<Process> processList = _processRepository.AsQueryable().ToList();
                List<CircularModel> models = ObjectConverter<Circular, CircularModel>.ConvertList(circulars).ToList();
                models = models.OrderBy(x => x.CircularDate).Select(x =>
                {
                    var proess = processList.FirstOrDefault(y => y.Code == x.ProcessCode);
                    if (proess != null)
                    {
                        x.ProcessCode = proess.Name;
                    }
                    return x;
                }).ToList();

                //foreach (var model in models)
                //{
                //    if (model.SenderId == userId)
                //    {
                //        model.IsReadOnly = true;
                //    }
                //}

                return models;
            }
        }

        public List<SelectModel> GetProcessSelectModelsByCircular(int circularId)
        {
            Circular circular = _circularRepository.Where(x => x.CircularId == circularId).FirstOrDefault();
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            string[] roles = ConfigurationResolver.Get().LoggedInUser.UserRoles;
            List<SelectModel> processModels = _circularRepository.GetSelectProcessModel(string.Join(",", roles));
            if (circular.ProcessCode.Equals("C") && ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault().Equals(Roles.Admin))
            {
                return processModels.Where(x => x.Value.Equals("S")).ToList();
            }
            else if (circular.ProcessCode.Equals("S") && ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault().Equals(Roles.Admin))
            {
                return processModels.Where(x => x.Value.Equals("S")).ToList();
            }
            else if (circular.ProcessCode.Equals("A") && ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault().Equals(Roles.Admin))
            {
                return processModels.Where(x => x.Value.Equals("P")).ToList();
            }
            else if (circular.ProcessCode.Equals("S") && ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault().Equals(Roles.SuperAdmin))
            {
                return processModels.Where(x => x.Value.Equals("A") || x.Value.Equals("S")).ToList();
            }
            else if (circular.ProcessCode.Equals("P") && ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault().Equals(Roles.SuperAdmin))
            {
                return processModels.Where(x => x.Value.Equals("P") || x.Value.Equals("S")).ToList();
            }
            return new List<SelectModel>();


        }

        public async Task<ApprovalDetailModel> SaveApprovalDetail(int approvalDetailId, ApprovalDetailModel model)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            ApprovalDetail approval = ObjectConverter<ApprovalDetailModel, ApprovalDetail>.Convert(model);
            approval.SenderId = model.SenderId;
            approval.ActionDate = DateTime.Now;

            Circular circular = await _circularRepository.FindOneAsync(x => x.CircularId == approval.CircularId);
            circular.AppRemarks = approval.Remarks;
            circular.SenderId = approval.SenderId;
            circular.ReceiverId = approval.ReceiverId;
            circular.ProcessCode = approval.ProcessCode;
            circular.AppRemarks = approval.Remarks;
            approval.CircularType = circular.CircularType;
            await _circularRepository.SaveAsync(circular);
            actionLogService.SaveActionLog(circular);
            await _approvalDetailRepository.SaveAsync(approval);
            actionLogService.SaveActionLog(approval);
            model.ApprovalDetailId = approval.ApprovalDetailId;
            return model;
        }

        public List<SelectModel> GetselectProcessModel()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            string[] roles = ConfigurationResolver.Get().LoggedInUser.UserRoles;
            List<SelectModel> processModels = _circularRepository.GetSelectProcessModel(string.Join(",", roles));

            return processModels;
        }

        public ApprovalDetailModel GetApprovalDetailByCircular(int circularId)
        {
            string loggedInUserRole = ConfigurationResolver.Get().LoggedInUser.UserRoles.FirstOrDefault();
            string userId = ConfigurationResolver.Get().LoggedInUser.UserId;
            ApprovalDetail approvalDetail = _approvalDetailRepository.Where(x => x.CircularId == circularId).ToList().LastOrDefault();
            if (approvalDetail==null)
            {
                return new ApprovalDetailModel() { SenderId=userId.ToGuid()};
            }

            //if (loggedInUserRole.Equals(Roles.Admin))
            //{
            //    approvalDetail.ReceiverId = approvalDetail.SenderId;
            //}

            //if (loggedInUserRole.Equals(Roles.SuperAdmin))
            //{
            //    approvalDetail.ReceiverId = approvalDetail.ReceiverId;
            //}
        
            ApprovalDetailModel model = ObjectConverter<ApprovalDetail, ApprovalDetailModel>.Convert(approvalDetail);
            return model;
        }
    }
}
