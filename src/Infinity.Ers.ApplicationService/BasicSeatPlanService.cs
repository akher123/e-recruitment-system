using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class BasicSeatPlanService : IBasicSeatPlanService
    {
        private readonly IErsBaseRepository<BasicSeatPlan> basicSeatPlanRepository;
        private readonly IErsBaseRepository<SeatPlanDetail> seatPlanDetailRepository;
        private readonly IErsBaseRepository<AppWiseSeatPlan> appWiseSeatPlanRepository;
        
        private readonly IActionLogService actionLogService;
        public BasicSeatPlanService(IErsBaseRepository<AppWiseSeatPlan> appWiseSeatPlanRepository,IErsBaseRepository<SeatPlanDetail> seatPlanDetailRepository, IActionLogService actionLogService, IErsBaseRepository<BasicSeatPlan> basicSeatPlanRepository)
        {
            this.basicSeatPlanRepository = basicSeatPlanRepository;
            this.actionLogService = actionLogService;
            this.seatPlanDetailRepository = seatPlanDetailRepository;
            this.appWiseSeatPlanRepository = appWiseSeatPlanRepository;
        }

        public async Task<List<BasicSeatPlanModel>> GetBasicSeatPlans()
        {
            List<BasicSeatPlan> cadreBasicSeatPlans = await basicSeatPlanRepository.FilterWithInclude(x => x.IsActive, "Circular", "CircularDetail.Post", "ExamType").ToListAsync();
            List<BasicSeatPlanModel> models = ObjectConverter<BasicSeatPlan, BasicSeatPlanModel>.ConvertList(cadreBasicSeatPlans).ToList();
            return models;
        }

        public async Task<BasicSeatPlanModel> GetBasicSeatPlan(int basicSeatPlanId)
        {
            if (basicSeatPlanId <= 0)
            {
                return new BasicSeatPlanModel();
            }
            BasicSeatPlan basicSeatPlan = await basicSeatPlanRepository.FindOneAsync(x => x.BasicSeatPlanId == basicSeatPlanId);
            if (basicSeatPlan == null)
            {
                throw new InfinityNotFoundException("Basic SeatPlan not Found!");
            }
            BasicSeatPlanModel model = ObjectConverter<BasicSeatPlan, BasicSeatPlanModel>.Convert(basicSeatPlan);
            return model;
        }

        public async Task<BasicSeatPlanModel> SaveBasicSeatPlan(int basicSeatPlanId, BasicSeatPlanModel model)
        {
            BasicSeatPlan BasicSeatPlan = await basicSeatPlanRepository.FindOneAsync(x => (x.CircularId == model.CircularId  && x.ExamTypeId == model.ExamTypeId) && x.BasicSeatPlanId != model.BasicSeatPlanId);
            if (BasicSeatPlan != null)
            {
                throw new InfinityInvalidDataException("Seatplan data already exist !");
            }
            BasicSeatPlan basicSeatPlan = ObjectConverter<BasicSeatPlanModel, BasicSeatPlan>.Convert(model);
            if (basicSeatPlanId > 0)
            {
                basicSeatPlan = await basicSeatPlanRepository.FindOneAsync(x => x.BasicSeatPlanId == basicSeatPlanId);
                if (basicSeatPlan == null)
                {
                    throw new InfinityNotFoundException("Basic SeatPlan not found!");
                }
                basicSeatPlan.ModifiedBy = model.ModifiedBy;
                basicSeatPlan.ModifiedDate = DateTime.Now;
            }
            else
            {
                basicSeatPlan.CreatedBy = model.CreatedBy;
                basicSeatPlan.CreatedDate = DateTime.Now;
                basicSeatPlan.IsActive = true;
            }
            basicSeatPlan.CircularId = model.CircularId;
            basicSeatPlan.CircularDetailId = model.CircularDetailId == 0 ? null : model.CircularDetailId;
            basicSeatPlan.ExamTypeId = model.ExamTypeId;
            await basicSeatPlanRepository.SaveAsync(basicSeatPlan);
            actionLogService.SaveActionLog(basicSeatPlan);
            return model;
        }

        public async Task<bool> DeleteBasicSeatPlan(int basicSeatPlanId)
        {

            if (basicSeatPlanId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            BasicSeatPlan basicSeatPlan = await basicSeatPlanRepository.FindOneAsync(x => x.BasicSeatPlanId == basicSeatPlanId);

            if (basicSeatPlan == null)
            {
                throw new InfinityNotFoundException("Seatplan not found");
            }
            else
            {
                IEnumerable<SeatPlanDetail> seatPlanDetails = await seatPlanDetailRepository.FilterAsync(x => x.BasicSeatPlanId == basicSeatPlanId);

                if (seatPlanDetails.Count() > 0)
                {
                    foreach (var seatPlanDetail in seatPlanDetails)
                    {
                        List<AppWiseSeatPlan> appWiseSeatPlan = appWiseSeatPlanRepository.Where(x => x.SeatPlanDetailId == seatPlanDetail.SeatPlanDetailId).ToList();
                        appWiseSeatPlanRepository.RemoveRange(appWiseSeatPlan);
                        await seatPlanDetailRepository.DeleteAsync(seatPlanDetail);
                    }
                }
                return await basicSeatPlanRepository.DeleteAsync(basicSeatPlan);
            }
        }

        public byte[] DownloadSeatPlan(int basicSeatPlanId)
        {
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            System.Data.DataTable seatPlanDatatable = basicSeatPlanRepository.ExecWithSqlQuery(string.Format("EXEC spGetSeatPlanReport {0}", basicSeatPlanId));
            var localReport = new LocalReport
            {
                DisplayName = "SeatPlan",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.SeatPlan.rdlc",
                EnableHyperlinks = true
            };

            var seatPlanDataSource = new ReportDataSource("SeatPlanDataSet", seatPlanDatatable);
            localReport.DataSources.Add(seatPlanDataSource);

            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }
    }
}
