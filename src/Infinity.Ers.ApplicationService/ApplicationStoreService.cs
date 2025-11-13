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
    public class ApplicationStoreService : IApplicationStoreService
    {
        private readonly IApplicationStoreRepository _applicationStoreRepository;
        private readonly IActionLogService _actionLogService;

        public ApplicationStoreService(IActionLogService actionLogService,IApplicationStoreRepository applicationStoreRepository)
        {
            _actionLogService = actionLogService;
            _applicationStoreRepository = applicationStoreRepository;
        }

        public async Task<bool> SaveApplication(int applicationId, ApplicationStoreModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Application data missing");
            }
        
            ApplicationStore application = ObjectConverter<ApplicationStoreModel, ApplicationStore>.Convert(model);
            if (applicationId > 0)
            {
                application = await _applicationStoreRepository.FindOneAsync(x => x.ApplicationId == applicationId);
                if (application == null)
                {
                    throw new InfinityNotFoundException("Application not found!");
                }
                application.ModifiedBy = model.ApplicantId.ToString();
                application.ModifiedDate = DateTime.Now;
            }
            else
            {
                if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
                {
                    throw new InfinityNotFoundException("Invalid Login Applicant User");
                }
                application.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                var appliedApplication = await _applicationStoreRepository.FindOneAsync(x => x.ApplicantId == application.ApplicantId && x.CircularId == model.CircularId && x.CircularDetailId == model.CircularDetailId);
                if (appliedApplication != null)
                {
                    throw new InfinityInvalidDataException("You have already applied !");
                }
                application.CreatedDate = DateTime.Now;
            }

            application.CircularId = model.CircularId;
            application.CircularDetailId = model.CircularDetailId;
            application.ExamCenterId = model.ExamCenterId;
            application.RegistrationNo = model.RegistrationNo;
            application.PaymentProviderId = model.PaymentProviderId;
            application.PaidAmount = model.PaidAmount;
            application.CadreTypeId = model.CadreTypeId;
            application.TrxID = model.TrxID;
            application.AppliedDate = DateTime.Now; ;
            application.PaidDate = model.PaidDate;
            application.IsPaid = model.IsPaid;
            application.IsEnglishVersion = model.IsEnglishVersion;
            application.ApplicationDetails = ObjectConverter<ApplicationDetailModel, ApplicationDetail>.ConvertList(model.ApplicationDetails);
            await _applicationStoreRepository.SaveWithHistoryAsync(application);
            _actionLogService.SaveActionLog(application);
            application.ApplicationId = application.ApplicationId;
            return application.ApplicationId > 0;
        }

        public object GetNonCadreApplicationList()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreApplicationList '{0}'", userId));
                return dataTable.ToJson();
            }
        }


        public object GetCadreApplicationList()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetCadreApplicationList '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public byte[] DownloadNonCadreApplicationForm(long applicationId, long circularDetailId)
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

            var parms = new Dictionary<string, object>();
            parms.Add("appliantId", applicantId);
            System.Data.DataTable applicantInfoDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetNonCadreApplicationFormReportData '{0}',{1},{2}", applicantId, applicationId, circularDetailId));
            System.Data.DataTable educationDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetHistoryEducations '{0}','{1}' ", applicantId,applicationId));
            System.Data.DataTable employmentDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetHistoryEmployments '{0}','{1}' ", applicantId, applicationId));
            var localReport = new LocalReport
            {
                DisplayName = "NonCaddreApplicationForm",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.NonCaddreApplicationForm.rdlc",
                EnableHyperlinks = true
            };

            var ApplicantDataSource = new ReportDataSource("ApplicantDataSet", applicantInfoDatatable);
            var EducationDataSource = new ReportDataSource("EducationDataSet", educationDatatable);
            var employmentDataSource = new ReportDataSource("EmploymentDataSet", employmentDatatable);

            localReport.DataSources.Add(ApplicantDataSource);
            localReport.DataSources.Add(EducationDataSource);
            localReport.DataSources.Add(employmentDataSource);

            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public byte[] DownloadCadreApplicationForm(long applicationId)
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            var parms = new Dictionary<string, object>();
            parms.Add("appliantId", applicantId);
            System.Data.DataTable applicantInfoDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetCadreApplicantionFormReportData '{0}',{1}", applicantId, applicationId));
            System.Data.DataTable cadreApplicationFormDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetCadreApplicationInformation '{0}',{1}", applicantId, applicationId));
            System.Data.DataTable educationDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spGetHistoryEducations '{0}','{1}' ", applicantId, applicationId));
            System.Data.DataTable PostSerialForCadreApplicationDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC [spGetPostSerialForCadreApplication] '{0}' ", applicationId));
            var localReport = new LocalReport
            {
                DisplayName = "CadreApplicationForm",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.CadreApplicationForm.rdlc",
                EnableHyperlinks = true
            };

            var ApplicantDataSource = new ReportDataSource("CadreApplicationFormDataSet", applicantInfoDatatable);
            var cadreApplicationFormDataSource = new ReportDataSource("CadreApplicationInformationDataSet", cadreApplicationFormDatatable);
            var EducationDataSource = new ReportDataSource("EducationDataSet", educationDatatable);
            var PostSerialForCadreApplicationDataSetDataSource = new ReportDataSource("PostSerialForCadreApplicationDataSet", PostSerialForCadreApplicationDatatable);
            

            localReport.DataSources.Add(ApplicantDataSource);
            localReport.DataSources.Add(EducationDataSource);
            localReport.DataSources.Add(cadreApplicationFormDataSource);
            localReport.DataSources.Add(PostSerialForCadreApplicationDataSetDataSource);
            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public object GetNonCadreAdmitCard()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreAdmitCardList '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public byte[] DownloadNonCadreAdmitCard(long applicationId)
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            System.Data.DataTable nonCadreAdmitCardDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spNonCadreAdmitCardDownload {0},'{1}'", applicationId, applicantId));
            var localReport = new LocalReport
            {
                DisplayName = "NonCadreAdmitCard",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.NonCadreAdmitCard.rdlc",
                EnableHyperlinks = true
            };

            var nonCadreAdmitCardDataSource = new ReportDataSource("NonCadreAdmitCardDataSet", nonCadreAdmitCardDatatable);
            localReport.DataSources.Add(nonCadreAdmitCardDataSource);
         
            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public object GetCadreAdmitCard()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                DataTable dataTable = _applicationStoreRepository.ExecWithSqlQuery(String.Format("exec spGetCadreAdmitCardList '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public byte[] DownloadCadreAdmitCard(long applicationId)
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            if (applicationId <= 0)
            {
                throw new InfinityNotFoundException("Something error happened when downloading Admitcard");
            }
            ApplicationStore application = _applicationStoreRepository.FindOne(x => x.ApplicationId == applicationId);
            System.Data.DataTable cadreAdmitCardDatatable = _applicationStoreRepository.ExecWithSqlQuery(string.Format("EXEC spCadreAdmitCardDownload {0},'{1}'", applicationId, applicantId));
            var localReport = new LocalReport
            {
                DisplayName = "CadreAdmitCard",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.CadreAdmitCard.rdlc",
                EnableHyperlinks = true
            };

            var cadreAdmitCardDataSource = new ReportDataSource("CadreAdmitCardDataSet", cadreAdmitCardDatatable);
            localReport.DataSources.Add(cadreAdmitCardDataSource);

            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }
    }
}
