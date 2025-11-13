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
    public class TrainingService : ITrainingService
    {
        private readonly ErsBaseRepository<Training> trainingRepository;
        private readonly IActionLogService _actionLogService;
        private readonly ErsBaseRepository<Applicant> applicantRepository;
        public TrainingService(IActionLogService actionLogService,ErsBaseRepository<Training> trainingRepository,
            ErsBaseRepository<Applicant> applicantRepository)
        {
            this.trainingRepository = trainingRepository;
            _actionLogService = actionLogService;
            this.applicantRepository = applicantRepository;
        }

        public List<TrainingModel> GetTrainings()
        {
            Guid applicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            List<Training> trainings = trainingRepository.Where(x => x.ApplicantId == applicantId).ToList();
            List<TrainingModel> models = ObjectConverter<Training, TrainingModel>.ConvertList(trainings.ToList()).ToList();
            return models;
        }

        public async Task<TrainingModel> GetTraining(int trainingId)
        {
            if (trainingId <= 0)
            {
                return new TrainingModel();
            }
            Training training = await trainingRepository.FindOneAsync(x => x.TrainingId == trainingId);

            if (training == null)
            {
                throw new InfinityNotFoundException("Training not found!");
            }
            TrainingModel model = ObjectConverter<Training, TrainingModel>.Convert(training);
            return model;
        }

        public async Task<TrainingModel> SaveTraining(int trainingId, TrainingModel model)
        {
            if (!IsApplicantExist())
            {
                throw new InfinityNotFoundException("Please add your Personal information first");
            }
            bool isExist = await trainingRepository.ExistsAsync(x =>(x.ApplicantId == model.ApplicantId && ( x.TopicsCovered==model.TopicsCovered && x.Institute==model.Institute && x.Address==model.Address && x.TraingingYear==model.TraingingYear && x.Duration==model.Duration && x.DurationType==model.DurationType) && x.TrainingId != model.TrainingId));
            if (isExist)
            {
                throw new InfinityInvalidDataException("Training data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Training data missing!");
            }

            Training training = ObjectConverter<TrainingModel, Training>.Convert(model);

            if (trainingId > 0)
            {
                training = await trainingRepository.FindOneAsync(x => x.TrainingId == trainingId);
                if (training == null)
                {
                    throw new InfinityNotFoundException("Training not found!");
                }
            }
            else
            {
                training.CreatedBy = model.CreatedBy;
                training.CreatedDate = DateTime.Now;
                training.IsActive = true;
            }
            training.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            training.TrainingTitle = model.TrainingTitle.ToUpper();
            training.Address = model.Address;
            training.Duration = model.Duration;
            training.Institute = model.Institute;
            training.TopicsCovered = model.TopicsCovered;
            training.ModifiedBy = model.ModifiedBy;
            training.ModifiedDate = model.ModifiedDate;
            training.DurationType = model.DurationType;
            await trainingRepository.SaveAsync(training);
            model.TrainingId = training.TrainingId;
            _actionLogService.SaveActionLog(model);
            return model;
        }
        public async Task<bool> DeleteTraining(int trainingId)
        {
            if (trainingId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Training training = await trainingRepository.FindOneAsync(x => x.TrainingId == trainingId);
            if (training == null)
            {
                throw new InfinityNotFoundException("Training not found!");
            }
            else
            {
                return await trainingRepository.DeleteAsync(training);
            }
        }

        public List<SelectModel> GetDurationTypeSelectModel()
        {
            string[] durationTypes = new string[] { "Year", "Month", "Day", "Hour" };
            List<SelectModel> selectModels = new List<SelectModel>();
            foreach (var durationType in durationTypes)
            {
                SelectModel selectModel = new SelectModel();
                selectModel.Text = durationType.ToString();
                selectModel.Value = durationType.ToString();
                selectModels.Add(selectModel);
            }
            return selectModels;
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
