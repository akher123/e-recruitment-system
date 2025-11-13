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
    public class EducationalQualificationService : IEducationalQualificationService
    {
        private readonly ErsBaseRepository<EducationQualification> _educationQualificationRepository;
        private readonly ErsBaseRepository<Result> _resultRepository;
        private readonly ErsBaseRepository<ExamCategory> _examCategoryRepository;
        private readonly ErsBaseRepository<Applicant> _applicantRepository;
        private readonly IActionLogService _actionLogService;
        public EducationalQualificationService(IActionLogService actionLogService, ErsBaseRepository<Applicant> applicantRepository, ErsBaseRepository<ExamCategory> examCategoryRepository, ErsBaseRepository<Result> resultRepository, ErsBaseRepository<EducationQualification> educationQualificationRepository)
        {
            _actionLogService = actionLogService;
            _educationQualificationRepository = educationQualificationRepository;
            _resultRepository = resultRepository;
            _examCategoryRepository = examCategoryRepository;
            _applicantRepository = applicantRepository;
        }

        public List<EducationQualificationModel> GetEducationalQualifications()
        {

            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            List<EducationQualification> educationQualifications = _educationQualificationRepository.FilterWithInclude(x => x.ApplicantId == applicantId, "Board", "ExamCategory", "Examination", "Subject", "Result").ToList();
            List<EducationQualificationModel> models = ObjectConverter<EducationQualification, EducationQualificationModel>.ConvertList(educationQualifications.ToList()).ToList();
            return models;
        }
        public async Task<EducationQualificationModel> GetEducationalQualification(int educationQualificationId)
        {
            if (educationQualificationId <= 0)
            {
                return new EducationQualificationModel() { ResultPublishDate = DateTime.Now };
            }
            EducationQualification educationQualification = await _educationQualificationRepository.FindOneAsync(x => x.EducationQualificationId == educationQualificationId, new List<string> { "ExamCategory" });

            if (educationQualification == null)
            {
                throw new InfinityNotFoundException("Educational Qualification not found!");
            }
            EducationQualificationModel model = ObjectConverter<EducationQualification, EducationQualificationModel>.Convert(educationQualification);
            return model;
        }

        public async Task<EducationQualificationModel> SaveEducationQualification(int educationQualificationId, EducationQualificationModel model)
        {
            Result result = await _resultRepository.FindOneAsync(x => x.ResultId == model.ResultId);
            CheckResult(result, model);

            if (!IsApplicantExist())
            {
                throw new InfinityNotFoundException("Please add your Personal information first");
            }


            bool isExist = await _educationQualificationRepository.ExistsAsync(x => x.ExamCategoryId == model.ExamCategoryId && x.ApplicantId == model.ApplicantId && x.EducationQualificationId != model.EducationQualificationId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Education Qualification data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Educational Qualification data missing");
            }

            ExamCategory examCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryId == model.ExamCategoryId);
            if (examCategory.ExamCategoryCode == "1")
            {
                Applicant applicant = await _applicantRepository.FindOneAsync(x => x.ApplicantId == model.ApplicantId);
                if (applicant.DateOfBirth.Year > Convert.ToInt32(model.PassingYear))
                {
                    throw new InfinityInvalidDataException("S.S.C equivalent passing year always greater than date of birth !");
                }
                if (applicant.DateOfBirth > model.ResultPublishDate)
                {
                    throw new InfinityInvalidDataException("S.S.C equivalent result publish date should not less than date of birth !");
                }

            }
            if (examCategory.ExamCategoryCode == "2")
            {
                ExamCategory exCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryCode == "1");

                EducationQualification ssc = _educationQualificationRepository.FindOne(x => x.ApplicantId == model.ApplicantId && x.ExamCategoryId == exCategory.ExamCategoryId);
                if (Convert.ToInt32(ssc.PassingYear) > Convert.ToInt32(model.PassingYear))
                {
                    throw new InfinityInvalidDataException("H.S.C equivalent passing year always greater than S.S.C passing year !");
                }
                if (ssc.ResultPublishDate > model.ResultPublishDate)
                {
                    throw new InfinityInvalidDataException("H.S.C equivalent result publish date should always greater than S.S.C equivalent result publish date !");
                }


            }
            if (examCategory.ExamCategoryCode == "3")
            {

                ExamCategory exCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryCode == "2");

                EducationQualification hsc = _educationQualificationRepository.FindOne(x => x.ApplicantId == model.ApplicantId && x.ExamCategoryId == exCategory.ExamCategoryId);
                if (Convert.ToInt32(hsc.PassingYear) > Convert.ToInt32(model.PassingYear))
                {
                    throw new InfinityInvalidDataException("Graduation equivalent passing year always greater than H.S.C passing year !");
                }
                if (hsc.ResultPublishDate > model.ResultPublishDate)
                {
                    throw new InfinityInvalidDataException("Graduation equivalent result publish date should always greater than H.S.C equivalent result publish date !");
                }

            }

            if (examCategory.ExamCategoryCode == "4")
            {
                ExamCategory exCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryCode == "3");

                EducationQualification graduation = _educationQualificationRepository.FindOne(x => x.ApplicantId == model.ApplicantId && x.ExamCategoryId == exCategory.ExamCategoryId);
                if (Convert.ToInt32(graduation.PassingYear) > Convert.ToInt32(model.PassingYear))
                {
                    throw new InfinityInvalidDataException("Master equivalent passing year always greater than H.S.C passing year !");
                }
                if (graduation.ResultPublishDate > model.ResultPublishDate)
                {
                    throw new InfinityInvalidDataException("Masters equivalent result publish date should always greater than graduation equivalent result publish date !");
                }

            }

            if (examCategory.ExamCategoryCode == "5")
            {
                ExamCategory exCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryCode == "3");

                EducationQualification graduation = _educationQualificationRepository.FindOne(x => x.ApplicantId == model.ApplicantId && x.ExamCategoryId == exCategory.ExamCategoryId);
                if (Convert.ToInt32(graduation.PassingYear) > Convert.ToInt32(model.PassingYear))
                {
                    throw new InfinityInvalidDataException("Additional educational qualification passing year always greater than masters or graduation passing year !");
                }
                if (graduation.ResultPublishDate > model.ResultPublishDate)
                {
                    throw new InfinityInvalidDataException("Additional educational qualification  result publish date should always greater than masters or graduation equivalent result publish date !");
                }

            }


            EducationQualification educationQualification = ObjectConverter<EducationQualificationModel, EducationQualification>.Convert(model);

            if (educationQualificationId > 0)
            {
                educationQualification = await _educationQualificationRepository.FindOneAsync(x => x.EducationQualificationId == educationQualificationId);
                if (educationQualification == null)
                {
                    throw new InfinityNotFoundException("Educational Qualification not found!");
                }
                educationQualification.ModifiedBy = model.ApplicantId.ToString();
                educationQualification.ModifiedDate = DateTime.Now;
            }
            else
            {
                educationQualification.CreatedDate = DateTime.Now;
            }
            educationQualification.ApplicantId = model.ApplicantId;
            educationQualification.ExamCategoryId = model.ExamCategoryId;
            educationQualification.ExaminationId = model.ExaminationId;
            educationQualification.BoardId = model.BoardId;
            educationQualification.Subjectid = model.Subjectid;
            educationQualification.Roll = model.Roll;
            educationQualification.RegNo = model.RegNo;
            educationQualification.ResultId = model.ResultId;
            educationQualification.Gpa = model.Gpa;
            educationQualification.IsVarified = model.IsVarified;
            educationQualification.ModifiedDate = model.ModifiedDate;
            educationQualification.PassingYear = model.PassingYear;
            educationQualification.CourseDuration = model.CourseDuration ?? "N/A";
            educationQualification.OtherInstituteName = model.OtherInstituteName;
            educationQualification.OtherSubjectName = model.OtherSubjectName;
            educationQualification.ResultPublishDate = model.ResultPublishDate;
            if (educationQualification.Gpa <= 0.0)
            {
                educationQualification.Gpa = GetAvgGpa(result.MinGPA, result.MaxGPA);
                educationQualification.ResultText = result.Name;
            }
            else
            {
                educationQualification.ResultText = educationQualification.Gpa.ToString();
            }
            string[] dvCodes = new[] { "1", "2", "3" };
            bool exist = !dvCodes.Contains(result.ResultCode);
            if (exist)
            {
                result = _resultRepository.FindOne(x=>(x.MinGPA <= educationQualification.Gpa||x.MinGPA>= educationQualification.Gpa)&& dvCodes.Contains(x.ResultCode));
                if (result != null)
                {

                    educationQualification.QResultCode = result.ResultCode;
                }
                else
                {
                    educationQualification.QResultCode = "1";
                }
            }
            else
            {
                educationQualification.QResultCode = result.ResultCode;
            }

            await _educationQualificationRepository.SaveAsync(educationQualification);
            _actionLogService.SaveActionLog(educationQualification);
            model.EducationQualificationId = educationQualification.EducationQualificationId;


            return model;
        }
        public async Task<bool> DeleteEducationalQualification(int educationQualificationId)
        {
            if (educationQualificationId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            EducationQualification educationQualification = await _educationQualificationRepository.FindOneAsync(x => x.EducationQualificationId == educationQualificationId);
            if (educationQualification == null)
            {
                throw new InfinityNotFoundException("Education Qualification not found!");
            }
            else
            {
                return await _educationQualificationRepository.DeleteAsync(educationQualification);
            }
        }

        public List<SelectModel> GetYearSelectModel()
        {
            int fromYear = PortalConfig.YearFrom;
            int toYear = DateTime.Now.Year;
            List<SelectModel> years = new List<SelectModel>();
            for (int year = fromYear; year <= toYear; year++)
            {
                SelectModel model = new SelectModel();
                model.Text = year.ToString();
                model.Value = year.ToString();
                years.Add(model);
            }
            return years;
        }

        public List<SelectModel> GetDurationSelectModel()
        {
            List<SelectModel> durations = new List<SelectModel>();
            for (int i = 1; i <= 5; i++)
            {
                SelectModel duration = new SelectModel();
                duration.Text = i.ToString();
                duration.Value = i.ToString();
                durations.Add(duration);
            }
            return durations;
        }

        private double GetAvgGpa(double min, double max)
        {
            return (min + min) / 2;
        }

        public bool IsApplicantExist()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                return _applicantRepository.Exists(x => x.ApplicantId == userId);
            }
        }

        private void CheckResult(Result result, EducationQualificationModel model)
        {
            if (result.ResultCode == "4" || result.ResultCode == "5")
            {
                if (model.Gpa < result.MinGPA || model.Gpa > result.MaxGPA)
                {
                    throw new InfinityInvalidDataException("Please enter valid GPA !");
                }
            }
        }
    }
}
