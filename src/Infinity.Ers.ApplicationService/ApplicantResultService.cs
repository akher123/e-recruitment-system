using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using Infinity.Ers;
using Infinity.Ers.Configuration;

namespace Infinity.Ers.ApplicationService
{
    public class ApplicantResultService : IApplicantResultService
    {
        private readonly IErsBaseRepository<ApplicantResult> applicantResultRepository;
        private readonly IErsBaseRepository<Circular> circularRepository;
        private readonly IErsBaseRepository<TempResult> tempResultRepository;
        private readonly IErsBaseRepository<ApplicantResultDetail> detailResultRepository;
        private readonly IActionLogService actionLogService;
        public ApplicantResultService(IActionLogService actionLogService,IErsBaseRepository<Circular> circularRepository,IErsBaseRepository<ApplicantResultDetail> detailResultRepository,IErsBaseRepository<ApplicantResult> applicantResultRepository, IErsBaseRepository<TempResult> tempResultRepository)
        {
            this.applicantResultRepository = applicantResultRepository;
            this.tempResultRepository = tempResultRepository;
            this.detailResultRepository = detailResultRepository;
            this.circularRepository = circularRepository;
            this.actionLogService = actionLogService;
        }

        public List<ApplicantResultModel> GetApplicantResults(int ps, int pn, string qs, out int total)
        {
            IQueryable<ApplicantResult> queryable = applicantResultRepository.FilterWithInclude(x => x.Circular.CircularTitle.Contains(qs) || String.IsNullOrEmpty(qs), "Circular", "CircularDetail.Post","ExamType");
            total = queryable.Count();
            queryable = queryable.OrderBy(x => x.Circular.RefId).Skip((pn - 1) * ps).Take(ps);
            List<ApplicantResultModel> models = ObjectConverter<ApplicantResult, ApplicantResultModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }

        public async Task<ApplicantResultModel> GetApplicantResult(int applicantResultId)
        {
            if (applicantResultId <= 0)
            {
                return new ApplicantResultModel();
            }
            ApplicantResult applicantResult = await applicantResultRepository.FindOneAsync(x => x.ApplicantResultId == applicantResultId);
            if (applicantResult == null)
            {
                throw new InfinityNotFoundException("Applicant Result not found");
            }
            ApplicantResultModel model = ObjectConverter<ApplicantResult, ApplicantResultModel>.Convert(applicantResult);
            return model;
        }

        public async Task<ApplicantResultModel> SaveApplicantResult(int applicantResultId, ApplicantResultModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Applicant Result data missing");
            }

            ApplicantResult applicantResult = await applicantResultRepository.FindOneAsync(x => x.CircularId == model.CircularId && x.CircularDetailId == model.CircularDetailId && x.ApplicantResultId != model.ApplicantResultId);

            if (applicantResult != null)
            {
                throw new InfinityInvalidDataException("Applicant Result data already exist !");
            }



            ApplicantResult result = ObjectConverter<ApplicantResultModel, ApplicantResult>.Convert(model);
            if (applicantResultId > 0)
            {
                result = await applicantResultRepository.FindOneAsync(x => x.ApplicantResultId == applicantResultId);
                if (result == null)
                {
                    throw new InfinityNotFoundException("Applicant Result not found !");
                }
                result.ModifiedDate = DateTime.Now;
                result.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                result.CreatedDate = DateTime.Now;
                result.CreatedBy = model.CreatedBy;
            }

            Circular circular = await circularRepository.FindOneAsync(x => x.CircularId == model.CircularId);
            if (circular != null)
            {
                if (circular.CircularType == 1)
                {
                    result.CircularDetailId = null;
                }
                else
                {
                    result.CircularDetailId = model.CircularDetailId;
                }
            }
            result.ExamTypeId = result.ExamTypeId;
            result.CircularId = model.CircularId;
            result.PassMark = model.PassMark;
            result.TotalMark = model.TotalMark;
            result.FilePath = model.FilePath;
            await applicantResultRepository.SaveAsync(result);
            actionLogService.SaveActionLog(result);
            return model;
        }

        public async Task<bool> ProcessOneApplicantResult(int applicantResultId)
        {
            ApplicantResult applicantResult = await applicantResultRepository.FindOneAsync(x =>  x.ApplicantResultId == applicantResultId);
            if (string.IsNullOrWhiteSpace(applicantResult.FilePath))
            {
                throw new InfinityArgumentMissingException("File not found");
            }
            tempResultRepository.Delete(x => x.TempResultId > 0);
            List<TempResult> tempResults = GetTempResluts(applicantResult.FilePath, applicantResultId);
            tempResultRepository.BlukInsert(tempResults);
            return true;
        }


        private List<TempResult> GetTempResluts(string filename,int applicantResultId)
        {
            string root = ConfigurationResolver.Get().ResultUploadFolder;
            string filePath = Path.Combine(root, filename);
            if (!File.Exists(filePath))
            {
                throw new InfinityArgumentMissingException("File not found");
            }
            string fileExtension = Path.GetExtension(filename);
            IWorkbook workBook;
            ISheet sheet;
            IRow row;
            using (FileStream openFile = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                if (string.Equals(fileExtension, ".xls", StringComparison.OrdinalIgnoreCase))
                {
                    workBook = new HSSFWorkbook(openFile);
                }
                else if (string.Equals(fileExtension, ".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    workBook = new XSSFWorkbook(openFile);
                }
                else
                {
                    throw new Exception("Invalid file");
                }
                sheet = workBook.GetSheetAt(0);
            }

            List<TempResult> results = new List<TempResult>();

            for (int rowNumber = 1; rowNumber <= sheet.LastRowNum; rowNumber++)
            {
                row = sheet.GetRow(rowNumber);
                if (row != null) //null is when the row only contains empty cells 
                {
                    TempResult result = new TempResult();
                    result.ApplicantId = row.GetStringValue(0).ToGuid();
                    result.RegNo = row.GetIntValue(1);
                    result.ResultText = row.GetStringValue(2);
                    result.MeritSl = row.GetIntValue(3);
                    result.ApplicantResultId = applicantResultId;
                    results.Add(result);
                }
              

            }

            return results;
        }

        public List<TempResultModel> GetTempApplicantResult(int applicantResultId)
        {
            IQueryable<TempResult>tempResults=  tempResultRepository.Where(x => x.ApplicantResultId == applicantResultId);
            List<TempResultModel> models = ObjectConverter<TempResult, TempResultModel>.ConvertList(tempResults.ToList()).ToList();
            return models;
        }

       

        public  bool ProcessFinalApplicantResult(int applicantResultId)
        {
            List<TempResult> tempResults = tempResultRepository.Where(x => x.ApplicantResultId == applicantResultId).OrderBy(x=>x.TempResultId).ToList();
            List<ApplicantResultDetail> applicationDetails = new List<ApplicantResultDetail>();
            foreach(var result in tempResults.Select((x, i) => new { Value = x, Index = i }))
            {
                ApplicantResultDetail resultDetail = new ApplicantResultDetail();
                resultDetail.ApplicantResultId = result.Value.ApplicantResultId;
                resultDetail.ApplicantId = result.Value.ApplicantId;
                resultDetail.RegNo = result.Value.RegNo;
                resultDetail.ResultText = result.Value.ResultText;
                resultDetail.MeriteSl = result.Value.MeritSl;
                applicationDetails.Add(resultDetail);
            }
            detailResultRepository.Delete(x=>x.ApplicantResultId== applicantResultId);
            detailResultRepository.BlukInsert(applicationDetails);
            return true;

        }

        public async Task<bool> DeleteApplicantResult(int applicantResultId)
        {
            await detailResultRepository.DeleteAsync(x => x.ApplicantResultId == applicantResultId);
            return await applicantResultRepository.DeleteAsync(x => x.ApplicantResultId == applicantResultId);
        }
    }
}
