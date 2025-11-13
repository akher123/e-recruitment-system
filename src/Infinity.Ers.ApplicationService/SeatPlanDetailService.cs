using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{

    public class SeatPlanDetailService : ISeatPlanDetailService
    {
        private readonly ErsBaseRepository<BasicSeatPlan> basicSeatPlanRepository;
        private readonly ErsBaseRepository<AppWiseSeatPlan> appWiseSeatPlanRepository;
        private readonly ErsBaseRepository<ExaminationCenter> divisionRepository;
        private readonly ErsBaseRepository<SeatPlanDetail> seatPlanDetailRepository;
        private readonly ErsBaseRepository<Circular> circularRepository;
        private readonly ErsBaseRepository<ApplicationDetail> applicationDetailRepository;
        private readonly ErsBaseRepository<ApplicationStore> applicationStoreRepository;
        private readonly IActionLogService actionLogService;
        public SeatPlanDetailService(ErsBaseRepository<ExaminationCenter> divisionRepository, IActionLogService actionLogService, ErsBaseRepository<AppWiseSeatPlan> appWiseSeatPlanRepository, ErsBaseRepository<BasicSeatPlan> basicSeatPlanRepository, ErsBaseRepository<Circular> circularRepository, ErsBaseRepository<ApplicationDetail> applicationDetailRepository, ErsBaseRepository<SeatPlanDetail> seatPlanDetailRepository, ErsBaseRepository<ApplicationStore> applicationStoreRepository)
        {
            this.seatPlanDetailRepository = seatPlanDetailRepository;
            this.applicationStoreRepository = applicationStoreRepository;
            this.applicationDetailRepository = applicationDetailRepository;
            this.circularRepository = circularRepository;
            this.basicSeatPlanRepository = basicSeatPlanRepository;
            this.appWiseSeatPlanRepository = appWiseSeatPlanRepository;
            this.actionLogService = actionLogService;
            this.divisionRepository = divisionRepository;
        }

        public List<SeatPlanDetailModel> GetSeatPlanDetails(int basicSeatPlanId)
        {
            IQueryable<SeatPlanDetail> queryable = seatPlanDetailRepository.FilterWithInclude(x => x.BasicSeatPlanId == basicSeatPlanId, "BasicSeatPlan", "ExaminationCenter", "District", "Upazilla", "ExamInstitute");
            List<SeatPlanDetailModel> models = ObjectConverter<SeatPlanDetail, SeatPlanDetailModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }


        public async Task<SeatPlanDetailModel> GetSeatPlanDetail(long seatPlanDetailId)
        {
            if (seatPlanDetailId <= 0)
            {
                return new SeatPlanDetailModel();
            }
            SeatPlanDetail seatPlanDetail = await seatPlanDetailRepository.FindOneAsync(x => x.SeatPlanDetailId == seatPlanDetailId);
            if (seatPlanDetail == null)
            {
                throw new InfinityNotFoundException("Seat Plan Detail not found !");
            }
            SeatPlanDetailModel model = ObjectConverter<SeatPlanDetail, SeatPlanDetailModel>.Convert(seatPlanDetail);
            return model;
        }

        public async Task<SeatPlanDetailModel> SaveSeatPlanDetail(int seatPlanDetailId, SeatPlanDetailModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Seat Plan Detail data missing");
            }

            if (model.RegNoFrom > model.RegNoTo )
            {
                throw new InfinityInvalidDataException("Invalid Range.");
            }
                ExaminationCenter divission = await divisionRepository.FindOneAsync(x => x.ExaminationCenterId == model.DivisionId);
            if (divission != null)
            {
                if (!(model.RegNoFrom >= divission.RegNumberFrom && model.RegNoTo <= divission.RegNumberTo))
                {
                    throw new InfinityInvalidDataException("The registration range is not existed in " + divission.Name + " division");
                }
            }

            if (model.SeatPlanDetailId <= 0)
            {
                IQueryable<SeatPlanDetail> seatPlanFrom = seatPlanDetailRepository.Where(x => x.RegNoFrom >= model.RegNoFrom && x.BasicSeatPlanId == model.BasicSeatPlanId).AsQueryable();
                if (seatPlanFrom.Any())
                {
                    IQueryable<SeatPlanDetail> seatPlanTo = seatPlanFrom.Where(x => x.RegNoTo <= model.RegNoTo && x.BasicSeatPlanId == model.BasicSeatPlanId).AsQueryable();
                    if (seatPlanTo.Any())
                    {
                        throw new InfinityInvalidDataException("Registration range already exist !");
                    }
                }

                SeatPlanDetail seatPlanUp = await seatPlanDetailRepository.FindOneAsync(x => x.BasicSeatPlanId == model.SeatPlanDetailId && x.DivisionId == model.DivisionId && x.DistrictId == model.DistrictId && x.UpazilaId == model.UpazilaId && x.ExamInstituteId == model.ExamInstituteId && x.RegNoFrom >= model.RegNoFrom && x.RegNoTo <= model.RegNoTo);

                if (seatPlanUp != null)
                {
                    throw new InfinityInvalidDataException("Seat Plan Detail data already exist !");
                }

            }
            SeatPlanDetail seatPlanDetail = ObjectConverter<SeatPlanDetailModel, SeatPlanDetail>.Convert(model);
            if (seatPlanDetailId > 0)
            {
                List<AppWiseSeatPlan> appWiseSeatPlan = appWiseSeatPlanRepository.Where(x => x.SeatPlanDetailId == seatPlanDetail.SeatPlanDetailId).ToList();
                appWiseSeatPlanRepository.RemoveRange(appWiseSeatPlan);
                seatPlanDetail = await seatPlanDetailRepository.FindOneAsync(x => x.SeatPlanDetailId == seatPlanDetailId);
                if (seatPlanDetail == null)
                {
                    throw new InfinityNotFoundException("Seat Plan Detail not found !");
                }
                seatPlanDetail.ModifiedDate = DateTime.Now;
                seatPlanDetail.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                seatPlanDetail.CreatedDate = DateTime.Now;
                seatPlanDetail.CreatedBy = model.CreatedBy;
            }
            seatPlanDetail.BasicSeatPlanId = model.BasicSeatPlanId;
            seatPlanDetail.DivisionId = model.DivisionId;
            seatPlanDetail.DistrictId = model.DistrictId;
            seatPlanDetail.UpazilaId = model.UpazilaId;
            seatPlanDetail.ExamInstituteId = model.ExamInstituteId;
            seatPlanDetail.RegNoFrom = model.RegNoFrom;
            seatPlanDetail.RegNoTo = model.RegNoTo;

            BasicSeatPlan basicSeatPlan = await basicSeatPlanRepository.FindOneAsync(x => x.BasicSeatPlanId == model.BasicSeatPlanId);
            if (basicSeatPlan == null)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            if (basicSeatPlan.CircularDetailId == null)
            {
                basicSeatPlan.CircularDetailId = 0;
            }

            List<ApplicationStore> applications = applicationStoreRepository.FilterWithInclude(x => x.CircularId == basicSeatPlan.CircularId && x.CircularDetailId == basicSeatPlan.CircularDetailId && x.IsPaid ).ToList();
            List<AppWiseSeatPlan> appWiseSeatPlans = new List<AppWiseSeatPlan>();
            if (applications.Any())
            {
               
                foreach (var application in applications)
                {                  
                    if (Convert.ToInt32(application.RegistrationNo) >= model.RegNoFrom && Convert.ToInt32(application.RegistrationNo) <= model.RegNoTo)
                    {
                        AppWiseSeatPlan appWiseSeatPlan = new AppWiseSeatPlan();
                        appWiseSeatPlan.ApplicantId = application.ApplicantId;
                        appWiseSeatPlan.ApplicationId = application.ApplicationId;
                        appWiseSeatPlan.RegNo = Convert.ToInt32(application.RegistrationNo);
                        appWiseSeatPlans.Add(appWiseSeatPlan);
                    }
                     
                }
            }
            seatPlanDetail.AppWiseSeatPlans = appWiseSeatPlans;
            await seatPlanDetailRepository.SaveAsync(seatPlanDetail);
            return model;
        }



        public async Task<bool> DeleteSeatPlanDetail(int seatPlanDetailId)
        {
            if (seatPlanDetailId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            SeatPlanDetail seatPlanDetail = await seatPlanDetailRepository.FindOneAsync(x => x.SeatPlanDetailId == seatPlanDetailId);
            if (seatPlanDetail == null)
            {
                throw new InfinityNotFoundException("Seat Plan Detail not found");
            }
            else
            {
                List<AppWiseSeatPlan> appWiseSeatPlan = appWiseSeatPlanRepository.Where(x => x.SeatPlanDetailId == seatPlanDetailId).ToList();
                appWiseSeatPlanRepository.RemoveRange(appWiseSeatPlan);
                return await seatPlanDetailRepository.DeleteAsync(seatPlanDetail);
            }
        }

        public object GetNonCadreSeatPlan()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = seatPlanDetailRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreSeatPlanByApplicant '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public object GetCadreSeatPlan()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = seatPlanDetailRepository.ExecWithSqlQuery(String.Format("exec spGetCadreSeatPlanByApplicant '{0}' ", userId));
                return dataTable.ToJson();
            }
        }

        public byte[] DownloadCenterDetail(int seatPlandetailId)
        {
            DataTable CenterDetailDatatable = seatPlanDetailRepository.ExecWithSqlQuery(string.Format("EXEC spGetCenterReport {0}", seatPlandetailId));

            var localReport = new LocalReport
            {
                DisplayName = "Center Detail",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.Center.rdlc",
                EnableHyperlinks = true
            };
            var CenterDetailDataSource = new ReportDataSource("CenterDataSet", CenterDetailDatatable);
            localReport.DataSources.Add(CenterDetailDataSource);

            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

    }
}
