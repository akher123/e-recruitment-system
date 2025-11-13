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
    public class EmploymentService : IEmploymentService
    {
        private readonly ErsBaseRepository<Employment> employmentRepository;
        private readonly ErsBaseRepository<Applicant> applicantRepository;
        private readonly IActionLogService actionLogService;
        public EmploymentService(IActionLogService actionLogService,ErsBaseRepository<Employment> employmentRepository, ErsBaseRepository<Applicant> applicantRepository)
        {
            this.employmentRepository = employmentRepository;
            this.applicantRepository = applicantRepository;
            this.actionLogService = actionLogService;
        }


        public List<EmploymentModel> GetEmployments()
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            List<Employment> employments = employmentRepository.FilterWithInclude(x => x.ApplicantId == applicantId,"EmploymentType").OrderByDescending(x=>x.FormDate).ToList();
            List<EmploymentModel> models = ObjectConverter<Employment, EmploymentModel>.ConvertList(employments.ToList()).ToList();
            return models;
        }
        public async Task<EmploymentModel> GetEmployment(int employmentId)
        {
            if (employmentId <= 0)
            {
                return new EmploymentModel() { FormDate = DateTime.Now, ToDate = DateTime.Now };
            }
            Employment employment = await employmentRepository.FindOneAsync(x => x.EmploymentId == employmentId, new List<string> { "EmploymentType" });

            if (employment == null)
            {
                throw new InfinityNotFoundException("Employment not found!");
            }
            EmploymentModel model = ObjectConverter<Employment, EmploymentModel>.Convert(employment);
            return model;
        }

        public async Task<EmploymentModel> SaveEmployment(int employmentId, EmploymentModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Employment data missing!");
            }
            if (!IsApplicantExist())
            {
                throw new InfinityNotFoundException("Please add your Personal information first");
            }
            Employment employment = ObjectConverter<EmploymentModel, Employment>.Convert(model);

            if (employmentId > 0)
            {
                employment = await employmentRepository.FindOneAsync(x => x.EmploymentId == employmentId);
                if (employment == null)
                {
                    throw new InfinityNotFoundException("Employment not found!");
                }
            }
            else
            {
                employment.CreatedBy = model.CreatedBy;
                employment.CreatedDate = DateTime.Now;
                employment.IsActive = true;
            }
            employment.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            employment.EmploymentTypeId = model.EmploymentTypeId;
            employment.CompanyName = model.CompanyName.ToUpper();
            employment.CompanyBusiness = model.CompanyBusiness;
            employment.Responsibilities = model.Responsibilities;
            employment.Designation = model.Designation;
            employment.Department = model.Department;
            employment.CompanyLocation = model.CompanyLocation;
            employment.FormDate = model.FormDate;
            employment.ToDate = model.ToDate;
            employment.Salary = model.Salary;
            employment.IsContinue = model.IsContinue;
            employment.ModifiedBy = model.ModifiedBy;
            employment.ModifiedDate = model.ModifiedDate;

            bool isContinue = employmentRepository.Exists(x =>( x.ApplicantId == employment.ApplicantId&&x.EmploymentId!=employment.EmploymentId )&& x.IsContinue==model.IsContinue);
            if (isContinue)
            {
                throw new InfinityInvalidDataException("Please update resign date of previous job !");
            }else
            {
                await employmentRepository.SaveAsync(employment);
                actionLogService.SaveActionLog(employment);
                model.EmploymentId = employment.EmploymentId;
            }
            return model;
        }

        public async Task<bool> DeleteEmployment(int employmentId)
        {
            if (employmentId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Employment employment = await employmentRepository.FindOneAsync(x => x.EmploymentId == employmentId);
            if (employment == null)
            {
                throw new InfinityNotFoundException("Employment not found!");
            }
            else
            {
                return await employmentRepository.DeleteAsync(employment);
            }

        }

        public string GetExperiance()
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            List<Employment> employments = employmentRepository.Where(x => x.ApplicantId == applicantId).ToList();
            int totalDays = 0;
            foreach (var emp in employments)
            {
                if (!emp.IsContinue)
                {
                    TimeSpan tsp = ( emp.ToDate.GetValueOrDefault()- emp.FormDate );
                    totalDays += Convert.ToInt32(tsp.TotalDays);
                }
                else
                {
                    TimeSpan tsp = ( DateTime.Now- emp.FormDate);
                    totalDays += Convert.ToInt32(tsp.TotalDays);
                }
               
            }
           DateTime date = new DateTime(new TimeSpan(totalDays, 0, 0, 0).Ticks);
           return string.Format("{0} year(s), {1} month(s) and {2} day(s)", date.Year - 1, date.Month - 1, date.Day - 1);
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
