using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ITrainingService
    {
        List<TrainingModel> GetTrainings();
        Task<TrainingModel> GetTraining(int trainingId);
        Task<TrainingModel> SaveTraining(int trainingId, TrainingModel model);
        Task<bool> DeleteTraining(int trainingId);
        List<SelectModel> GetDurationTypeSelectModel();
    }
}
