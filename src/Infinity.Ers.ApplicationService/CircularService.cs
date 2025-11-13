
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.Data;
using Infinity.Ers.ApplicationService.SeviceModels;
using Microsoft.Reporting.WebForms;
using Infinity.Ers.Configuration;
using System.Data;
using System.Data.Entity;
using Infinity.Ers.Data.DataModel;
using System.Transactions;

namespace Infinity.Ers.ApplicationService
{
    public class CircularService : ICircularService
    {
        private readonly ICircularRepository _circularRepository;
        private readonly ErsBaseRepository<CircularExamCenter> circularExamCenterRepository;
        private readonly ErsBaseRepository<ExaminationCenter> examinationCenterRepository;
        private readonly IErsBaseRepository<CircularDetail> _circularDetailRepository;
        private readonly IErsBaseRepository<CircularDetailSubject> _circularDetailSubjectRepository;
        private readonly IErsBaseRepository<ApplicantEligiblePost> _applicantEligiblePostRepository;
        private readonly IActionLogService actionLogService;
        private readonly IErsBaseRepository<SeatPlanDetail> _seatPalnDetailPostRepository;
        public CircularService(IActionLogService actionLogService, IErsBaseRepository<SeatPlanDetail> seatPalnDetailPostRepository, IErsBaseRepository<ApplicantEligiblePost> applicantEligiblePostRepository, IErsBaseRepository<CircularDetailSubject> circularDetailSubjectRepository, IErsBaseRepository<CircularDetail> circularDetailRepository, ICircularRepository circularRepository, ErsBaseRepository<ExaminationCenter> examinationCenterRepository, ErsBaseRepository<CircularExamCenter> circularExamCenterRepository)
        {
            this._circularDetailRepository = circularDetailRepository;
            this._circularDetailSubjectRepository = circularDetailSubjectRepository;
            this._circularRepository = circularRepository;
            this.circularExamCenterRepository = circularExamCenterRepository;
            this.examinationCenterRepository = examinationCenterRepository;
            this._applicantEligiblePostRepository = applicantEligiblePostRepository;
            this._seatPalnDetailPostRepository = seatPalnDetailPostRepository;
            this.actionLogService = actionLogService;
        }
        public List<CircularModel> Getcirculars(int circularType, int pageSize, int pageNumber, string qs, out int total)
        {
            string userId = ConfigurationResolver.Get().LoggedInUser.UserId;

            string published = XStatus.P.ToString();
            IQueryable<Circular> applicants = _circularRepository
                .FilterWithInclude(x => x.CircularType == circularType 
                && ( (x.CircularDate<DateTime.Now && x.ValidUptoDate <DateTime.Now) || (x.CircularDate > DateTime.Now && x.ValidUptoDate > DateTime.Now) ||(x.CircularDate <= DateTime.Now && x.ValidUptoDate >= DateTime.Now && x.ProcessCode !="P"))
                && ((x.CircularNumber.Contains(qs))
                || x.CircularTitle.Contains(qs)
                || x.RefId.Contains(qs)
                || string.IsNullOrEmpty(qs)), "Ministry");
            total = applicants.Count();
            applicants = applicants.OrderByDescending(x => x.CircularDate).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<CircularModel> models = ObjectConverter<Circular, CircularModel>.ConvertList(applicants.ToList()).ToList();
            return models;
        }
        public async Task<CircularModel> GetCircular(long circularId)
        {
            if (circularId == 0)
            {
                return new CircularModel()
                {
                    CircularDate = DateTime.Now,
                    AgeEstimationDate = DateTime.Now,
                    ValidUptoDate = DateTime.Now
                };
            }
            Circular circular = await _circularRepository.FindOneAsync(x => x.CircularId == circularId);
            if (circular == null)
            {
                throw new InfinityNotFoundException("Circular not found");
            }
            CircularModel model = ObjectConverter<Circular, CircularModel>.Convert(circular);
            return model;
        }

      


        public async Task<CircularModel> SaveCircular(long circularId, CircularModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Circular data missing");
            }
            Circular circular = ObjectConverter<CircularModel, Circular>.Convert(model);
            if (circularId > 0)
            {
                circular = await _circularRepository.FindOneAsync(x => x.CircularId == circularId);
                if (circular == null)
                {
                    throw new InfinityNotFoundException("Circular Info not found !");
                }
                circular.ModifiedBy = model.ModifiedBy;
                circular.ModifiedDate = model.ModifiedDate;
            }
            else
            {
                circular.CreatedBy = model.CreatedBy;
                circular.CreatedDate = DateTime.Now;
                circular.IsActive = true;
                circular.RefId = GetNewCircularRefId(circular.CircularType);
            }
            circular.MinistryId = model.MinistryId;
            circular.CircularNumber = model.CircularNumber;
            circular.BookRefNo = model.BookRefNo;
            circular.FileName = model.FileName;
            circular.CircularType = model.CircularType;
            circular.CircularTitle = model.CircularTitle;
            circular.Remarks = model.Remarks;
            circular.ValidUptoDate = model.ValidUptoDate;
            circular.CircularDate = model.CircularDate;
            circular.AgeEstimationDate = model.AgeEstimationDate;
            await _circularRepository.SaveAsync(circular);
            model.CircularId = circular.CircularId;
            actionLogService.SaveActionLog(circular);
            return model;
        }
        public async Task<bool> DeleteCircular(long circularId)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }

            bool deleted = false;
            Circular circular = await _circularRepository.FindOneAsync(x => x.CircularId == circularId);
            if (circular.ProcessCode == XStatus.P.ToString())
            {
                throw new InfinityArgumentMissingException("The circular already published ! You can't delete.");
            }
            if (circular.ProcessCode == XStatus.S.ToString())
            {
                throw new InfinityArgumentMissingException("The circular is in send mode ! You can't delete.");
            }
            List<CircularDetail> circularDetails = _circularDetailRepository.Where(x => x.CircularId == circularId).ToList();
            foreach (var cd in circularDetails)
            {
                _circularDetailSubjectRepository.Delete(x => x.CircularDetailId == cd.CircularDetailId);
                _circularDetailRepository.Delete(x => x.CircularDetailId == cd.CircularDetailId);
            }
            _applicantEligiblePostRepository.Delete(x => x.CircularId == circular.CircularId);
            if (circular == null)
            {
                throw new InfinityNotFoundException("Circular not found");
            }
            else
            {
                deleted = await _circularRepository.DeleteAsync(circular);
            }

            return deleted;

        }

        public async Task<List<SelectModel>> GetCircularSelectModels()
        {
            IQueryable<Circular> queryable = _circularRepository.Where(x => x.IsActive && x.ProcessCode.Equals("P") && x.ValidUptoDate >= DateTime.Today);
            List<Circular> circulars = await queryable.ToListAsync();
            List<SelectModel> subjeSelectModels = circulars.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.CircularTitle, x.BookRefNo),
                Value = x.CircularId
            }).ToList();
            return subjeSelectModels;
        }

        public async Task<List<SelectModel>> GetCircularByCircularType(int circularType)
        {
            IQueryable<Circular> queryable = _circularRepository.Where(x => x.IsActive && x.CircularType == circularType);
            List<Circular> circulars = await queryable.ToListAsync();
            List<SelectModel> subjeSelectModels = circulars.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.CircularTitle, x.BookRefNo),
                Value = x.CircularId
            }).ToList();
            return subjeSelectModels;
        }

        public byte[] GetCircularReport(long circularId)
        {
            // string procedureName = "spCircular";
            var parms = new Dictionary<string, object>();
            parms.Add("circularId", circularId);
            System.Data.DataTable circularDatatable = _circularRepository.ExecWithSqlQuery(string.Format("EXEC spCircular {0}", circularId));
            var localReport = new LocalReport
            {
                DisplayName = "Circular",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.circularReport.rdlc",
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var reportDataSource = new ReportDataSource("CircularDSet", circularDatatable);
            localReport.DataSources.Add(reportDataSource);
            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public object GetCadreCirculars()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetCadreCircularList '{0}' ", userId));
                return dataTable.ToJson();

            }
        }

        public object GetNonCadreCirculars()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreCircularList '{0}' ", userId));
                return dataTable.ToJson();

            }
        }

        public object GetNonCadreCircularDetail(long circularId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadrePostList '{0}', {1}", userId, circularId));
                return dataTable.ToJson();
            }
        }

        public object GetNonCadreApplicationForm(long circularDetailId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadrePostDetail '{0}', {1}", userId, circularDetailId));
                return dataTable.ToJson().FirstOrDefault();

            }
        }

        public async Task<List<ApplicationDetailModel>> GetCadrePostListAsync(int cadreTypeId, int circularId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                List<CadrePost> cadrePostList = await _circularRepository.GetCadrePostList(userId, cadreTypeId, circularId);
                List<ApplicationDetailModel> models = ObjectConverter<CadrePost, ApplicationDetailModel>.ConvertList(cadrePostList.ToList()).ToList();
                return models;
            }
        }



        public List<ExaminationCenterModel> GetCircularExamCenters(long circularId, long crdetailId)
        {
            List<ExaminationCenter> list = examinationCenterRepository.Where(x => x.IsActive).ToList();
            List<ExaminationCenterModel> models = ObjectConverter<ExaminationCenter, ExaminationCenterModel>.ConvertList(list).ToList();
            List<CircularExamCenter> clist = new List<CircularExamCenter>();
            if (circularId > 0)
            {
                clist = circularExamCenterRepository.Where(x => x.CircularId == circularId).ToList();
            }
            if (crdetailId > 0)
            {
                clist = circularExamCenterRepository.Where(x => x.CircularDetailId == crdetailId).ToList();
            }
            models = models.Select(x =>
            {
                x.IsActive = clist.Any(y => y.ExaminationCenterId == x.ExaminationCenterId);
                return x;
            }).ToList();
            return models;

        }

        public string GetNewCircularRefId(int circularType)
        {

            string maxRefId = "";
            string prifix = "NCC";
            if (circularType == (int)CircularType.Cadre)
            {
                prifix = "BCS";
            }
            maxRefId = _circularRepository.Where(x => x.CircularType == circularType && x.RefId.Substring(0, 3) == prifix).ToList().Max(x => x.RefId.Substring(3, 5)) ?? "0";
            maxRefId = maxRefId.PadingWith(5, prifix);
            return maxRefId;
        }

        public List<CircularModel> GetCircularList()
        {
            string published = XStatus.P.ToString();
            IQueryable<Circular> applicants = _circularRepository.FilterWithInclude(x => x.IsActive && x.ProcessCode == published && x.CircularDate <= DateTime.Now && x.ValidUptoDate>=DateTime.Now, "Ministry").OrderBy(x=>x.CircularType).ThenByDescending(x=>x.CircularDate);
            List<CircularModel> models = ObjectConverter<Circular, CircularModel>.ConvertList(applicants.ToList()).ToList();
            return models;
        }


      

        public object GetEligiblePosts(int circularId)
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                string userId = ConfigurationResolver.Get().LoggedInUser.UserId;
                DataTable dataTable = _circularRepository.ExecWithSqlQuery(String.Format("exec spGetCircularWiseApplicantEligiblePost '{0}','{1}'", userId, circularId));
                return dataTable.ToJson();
            }
        }

        public async Task<List<SelectModel>> GetCircularSelectModelByTypes(int circularTypeId)
        {
            IQueryable<Circular> queryable = _circularRepository.Where(x => x.IsActive && x.CircularType == circularTypeId);
            List<Circular> circulars = await queryable.ToListAsync();
            List<SelectModel> subjeSelectModels = circulars.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.CircularTitle, x.BookRefNo),
                Value = x.CircularId
            }).ToList();
            return subjeSelectModels;
        }
    }
}
