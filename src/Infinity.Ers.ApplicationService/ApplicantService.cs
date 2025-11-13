using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Reporting.WebForms;
namespace Infinity.Ers.ApplicationService
{
    public class ApplicantService : IApplicantService
    {
        private readonly IErsBaseRepository<Applicant> _applicantRepository;
        private readonly IErsBaseRepository<FaqQuestion> _faqQuestionRepository;
        private readonly IErsBaseRepository<EducationQualification> _educationQualificationRepository;
        private readonly IErsBaseRepository<Result> _resultRepository;
        private readonly IBoardResultService _boardResultService;
        private readonly IActionLogService _actionLogService;
        public ApplicantService(IActionLogService actionLogService, IErsBaseRepository<Result> resultRepository, IErsBaseRepository<FaqQuestion> faqQuestionRepository, IErsBaseRepository<Applicant> applicantRepository, IErsBaseRepository<EducationQualification> educationQualificationRepository, IBoardResultService boardResultRepository)
        {
            _actionLogService = actionLogService;
            _applicantRepository = applicantRepository;
            _faqQuestionRepository = faqQuestionRepository;
            _educationQualificationRepository = educationQualificationRepository;
            _boardResultService = boardResultRepository;
            _resultRepository = resultRepository;
        }
        public async Task<ApplicantModel> GetApplicant()
        {

            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                Applicant applicant = await _applicantRepository.FindOneAsync(x => x.ApplicantId == userId, new List<string> { "Address.District", "Address1.District", "Address.Upazilla", "Address1.Upazilla", "BloodGroup", "Country", "EthnicGroup", "FreedomFighter", "Gender", "Handicapped", "MaritalType", "Religion" });
                if (applicant == null)
                {
                    return new ApplicantModel() { DateOfBirth = DateTime.Now.AddYears(-18), Address1 = new AddressModel(), Address = new AddressModel() };
                }
                ApplicantModel model = ObjectConverter<Applicant, ApplicantModel>.Convert(applicant);
                model.Age = model.DateOfBirth.ToPeriod(DateTime.Now);
                return model;
            }
        }

        public async Task<ApplicantModel> SaveApplicant(ApplicantModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Applicant data missing");
            }

            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            Applicant applicant = ObjectConverter<ApplicantModel, Applicant>.Convert(model);
            applicant = _applicantRepository.AsQueryable().Include(x => x.Address).Include(x => x.Address1).FirstOrDefault(x => x.ApplicantId == userId);
            if (applicant != null)
            {
                applicant.ApplicantName = model.ApplicantName;
                applicant.ApplicantNameBangla = model.ApplicantNameBangla;
                applicant.FatherName = model.FatherName;
                applicant.FatherNameBangla = model.FatherNameBangla;
                applicant.MotherName = model.MotherName;
                applicant.MotherNameBangla = model.MotherNameBangla;
                applicant.DateOfBirth = model.DateOfBirth;
                applicant.Email = model.Email;
                applicant.MobileNumber = model.MobileNumber;
                applicant.AlterMobileNumber = model.AlterMobileNumber;
                applicant.GenderId = model.GenderId;
                applicant.EthnicGroupId = model.EthnicGroupId;
                applicant.HandicappedId = model.HandicappedId;
                applicant.FreedomFighterId = model.FreedomFighterId;
                applicant.MaritailTypeId = model.MaritailTypeId;
                applicant.CountryId = model.CountryId;
                applicant.NationalId = model.NationalId;
                applicant.Height = model.Height;
                applicant.Weight = model.Weight;
                applicant.ChestWidth = model.ChestWidth;
                applicant.ReligionId = model.ReligionId;
                applicant.BloodGroupId = model.BloodGroupId;
                applicant.BloodGroupId = model.BloodGroupId;
                applicant.ModifiedDate = DateTime.Now;
                applicant.IsSameAddress = model.IsSameAddress;
                applicant.ImageUrl = model.ImageUrl;
                applicant.SignatureUrl = model.SignatureUrl;
                applicant.ModifiedBy = model.ApplicantId.ToString();
                applicant.SpouseName = model.SpouseName;
                
                applicant.Address1.CareOf = model.Address1.CareOf;
                applicant.Address1.DistrictId = model.Address1.DistrictId;
                applicant.Address1.UpazillaId = model.Address1.UpazillaId;
                applicant.Address1.PostOfficeName = model.Address1.PostOfficeName;
                applicant.Address1.OtherUpazilla = model.Address1.OtherUpazilla;
                applicant.Address1.PostCode = model.Address1.PostCode;
                applicant.Address1.AddressDetail = model.Address1.AddressDetail;
                applicant.Address1.ModifiedDate = DateTime.Now;
                applicant.Address1.ModifiedBy = model.ApplicantId.ToString();

                applicant.Address.CareOf = model.Address.CareOf;
                applicant.Address.DistrictId = model.Address.DistrictId;
                applicant.Address.UpazillaId = model.Address.UpazillaId;
                applicant.Address.PostOfficeName = model.Address.PostOfficeName;
                applicant.Address.OtherUpazilla = model.Address.OtherUpazilla;
                applicant.Address.PostCode = model.Address.PostCode;
                applicant.Address.AddressDetail = model.Address.AddressDetail;
                applicant.Address.ModifiedDate = DateTime.Now;
                applicant.Address.ModifiedBy = model.ApplicantId.ToString();
            }
            else
            {
                applicant = ObjectConverter<ApplicantModel, Applicant>.Convert(model);
                applicant.ApplicantId = userId;
                applicant.UserRefId = userId.GenerateId().ToUpper();
                applicant.CreatedDate = DateTime.Now;
                applicant.Address1.CreatedDate = DateTime.Now;
                applicant.Address.CreatedDate = DateTime.Now;
            }
            await _applicantRepository.SaveAsync(applicant);
            applicant.ImageUrl = "";
            applicant.SignatureUrl = "";
            _actionLogService.SaveActionLog(applicant);
            
            return model;
        }
        public async Task<ApplicantModel> SaveApplicant(ApplicantModel model, EducationBoardResult edbr)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Applicant data missing");
            }

            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            Applicant applicant = ObjectConverter<ApplicantModel, Applicant>.Convert(model);
            applicant = _applicantRepository.AsQueryable().Include(x => x.Address).Include(x => x.Address1).FirstOrDefault(x => x.ApplicantId == userId);
            if (applicant != null)
            {
                applicant.ApplicantName = model.ApplicantName.ToUpper();
                applicant.ApplicantNameBangla = model.ApplicantNameBangla;
                applicant.FatherName = model.FatherName.ToUpper();
                applicant.FatherNameBangla = model.FatherNameBangla;
                applicant.MotherName = model.MotherName.ToUpper();
                applicant.MotherNameBangla = model.MotherNameBangla;
                applicant.DateOfBirth = model.DateOfBirth;
                applicant.Email = model.Email;
                applicant.MobileNumber = model.MobileNumber;
                applicant.AlterMobileNumber = model.AlterMobileNumber;
                applicant.GenderId = model.GenderId;
                applicant.EthnicGroupId = model.EthnicGroupId;
                applicant.HandicappedId = model.HandicappedId;
                applicant.FreedomFighterId = model.FreedomFighterId;
                applicant.MaritailTypeId = model.MaritailTypeId;
                applicant.CountryId = model.CountryId;
                applicant.NationalId = model.NationalId;
                applicant.Height = model.Height;
                applicant.Weight = model.Weight;
                applicant.ChestWidth = model.ChestWidth;
                applicant.ReligionId = model.ReligionId;
                applicant.BloodGroupId = model.BloodGroupId;
                applicant.BloodGroupId = model.BloodGroupId;
                applicant.ModifiedDate = DateTime.Now;
                applicant.IsSameAddress = model.IsSameAddress;
                applicant.ImageUrl = model.ImageUrl;
                applicant.SignatureUrl = model.SignatureUrl;
                applicant.ModifiedBy = model.ApplicantId.ToString();
                applicant.SpouseName = model.SpouseName;

                applicant.Address1.CareOf = model.Address1.CareOf;
                applicant.Address1.DistrictId = model.Address1.DistrictId;
                applicant.Address1.UpazillaId = model.Address1.UpazillaId;
                applicant.Address1.PostOfficeName = model.Address1.PostOfficeName;
                applicant.Address1.OtherUpazilla = model.Address1.OtherUpazilla;
                applicant.Address1.PostCode = model.Address1.PostCode.ToUpper();
                applicant.Address1.AddressDetail = model.Address1.AddressDetail;
                applicant.Address1.ModifiedDate = DateTime.Now;
                applicant.Address1.ModifiedBy = model.ApplicantId.ToString();

                applicant.Address.CareOf = model.Address.CareOf;
                applicant.Address.DistrictId = model.Address.DistrictId;
                applicant.Address.UpazillaId = model.Address.UpazillaId;
                applicant.Address.PostOfficeName = model.Address.PostOfficeName;
                applicant.Address.OtherUpazilla = model.Address.OtherUpazilla;
                applicant.Address.PostCode = model.Address.PostCode.ToUpper();
                applicant.Address.AddressDetail = model.Address.AddressDetail;
                applicant.Address.ModifiedDate = DateTime.Now;
                applicant.Address.ModifiedBy = model.ApplicantId.ToString();
            }
            else
            {
                applicant = ObjectConverter<ApplicantModel, Applicant>.Convert(model);
                applicant.ApplicantId = userId;
                applicant.UserRefId = userId.GenerateId().ToUpper();
                applicant.CreatedDate = DateTime.Now;
                applicant.Address1.CreatedDate = DateTime.Now;
                applicant.Address.CreatedDate = DateTime.Now;

            }
            int year = Convert.ToInt32(edbr.PassingYear);
            if (year >1995)
            {
                if (edbr.EducationType != "4")
                {
                    if (!IsExistSscResult(userId, 3))
                    {
                        applicant.EducationQualifications = new List<EducationQualification>();
                        EducationQualification educationQualification = GetEducation(edbr);
                        educationQualification.ApplicantId = applicant.ApplicantId;
                        educationQualification.CreatedDate = applicant.CreatedDate;
                        applicant.EducationQualifications.Add(educationQualification);
                    }
                }
            
            }
          
            await _applicantRepository.SaveAsync(applicant);
            applicant.ImageUrl = "";
            applicant.SignatureUrl = "";
            _actionLogService.SaveActionLog(applicant);
            return model;
        }

        public Object GetApplicantDashboard()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                DataTable dataTable = _applicantRepository.ExecWithSqlQuery(String.Format("exec spGetApplicantDashboard '{0}' ", userId));
                return dataTable.ToJson().First();
            }
        }

        public byte[] DownloadResume()
        {

            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            // string procedureName = "spCircular";
            var parms = new Dictionary<string, object>();
            parms.Add("appliantId", applicantId);
            System.Data.DataTable applicantInfoDatatable = _applicantRepository.ExecWithSqlQuery(string.Format("EXEC spGetApplicantInfo '{0}' ", applicantId));
            System.Data.DataTable educationDatatable = _applicantRepository.ExecWithSqlQuery(string.Format("EXEC spGetEducations '{0}' ", applicantId));
            System.Data.DataTable employmentDatatable = _applicantRepository.ExecWithSqlQuery(string.Format("EXEC spGetEmployments '{0}' ", applicantId));
            System.Data.DataTable trainingDatatable = _applicantRepository.ExecWithSqlQuery(string.Format("EXEC spGetTrainings '{0}' ", applicantId));
            System.Data.DataTable memberShipDatatable = _applicantRepository.ExecWithSqlQuery(string.Format("EXEC spGetMemberShips '{0}' ", applicantId));

            var localReport = new LocalReport
            {
                DisplayName = "ApplicantResume",
                ReportEmbeddedResource = "Infinity.Ers.ApplicationService.Reports.ApplicantResume.rdlc",
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var ApplicantDataSource = new ReportDataSource("ApplicantDataSet", applicantInfoDatatable);
            var EducationDataSource = new ReportDataSource("EducationDataSet", educationDatatable);
            var employmentDataSource = new ReportDataSource("EmploymentDataSet", employmentDatatable);
            var membershipDataSource = new ReportDataSource("MembershipDataSet", memberShipDatatable);
            var trainingDataSource = new ReportDataSource("TrainingDataSet", trainingDatatable);

            localReport.DataSources.Add(ApplicantDataSource);
            localReport.DataSources.Add(EducationDataSource);
            localReport.DataSources.Add(employmentDataSource);
            localReport.DataSources.Add(membershipDataSource);
            localReport.DataSources.Add(trainingDataSource);

            // Render the report as PDF.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public object GetResults()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                DataTable dataTable = _applicantRepository.ExecWithSqlQuery(String.Format("exec spGetNonCadreResultsByApplicant '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public object GetCadreResults()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                DataTable dataTable = _applicantRepository.ExecWithSqlQuery(String.Format("exec spGetCadreResultByApplicant '{0}'", userId));
                return dataTable.ToJson();
            }
        }

        public bool IsExistSscResult(Guid userId, int examCategoryId)
        {
            return _educationQualificationRepository.Exists(x => x.ApplicantId == userId && x.ExamCategoryId == examCategoryId);
        }

        private EducationQualification GetEducation(EducationBoardResult edbr)
        {

            BoardResultModel boardResult = _boardResultService.GetSSCBoardResult(edbr.EducationBoard, edbr.EducationType, edbr.PassingYear, edbr.RegistrationNumber, edbr.RollNumber);
            EducationQualification education = new EducationQualification();
            education.ExamCategoryId = boardResult.ExamCategoryId1;
            education.ExaminationId = boardResult.ExaminationId1;
            education.BoardId = boardResult.BoardId1;
            education.Subjectid = boardResult.SubjectId1;
            education.Roll = boardResult.Roll;
            education.RegNo = boardResult.RegNo;
            education.ResultId = boardResult.ResultId1;
            education.Gpa = boardResult.Gpa;
            education.PassingYear = boardResult.PassingYear;
            education.CourseDuration = "N/A";
            education.ResultPublishDate = boardResult.ResultPublishDate;
            education.ResultPublishDate = boardResult.ResultPublishDate;
            education.ResultText = boardResult.ResultText;
            education.IsVarified = true;
            return education;
        }
    }
}
