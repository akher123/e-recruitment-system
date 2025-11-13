using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class CircularExamCenterService: ICircularExamCenterService
    {
        private readonly IErsBaseRepository<CircularExamCenter> circularExamCenterRepository;
        private readonly IActionLogService actionLogService;
        public CircularExamCenterService(IActionLogService actionLogService,IErsBaseRepository<CircularExamCenter> circularExamCenterRepository)
        {
            this.actionLogService = actionLogService;
            this.circularExamCenterRepository = circularExamCenterRepository;
        }

        public async Task<List<SelectModel>> GetExaminationCentersSelectModelByCircularDetailId(int circularDetailId)
        {
            List<CircularExamCenter> nonCadreExaminationCenter = await circularExamCenterRepository.FilterWithInclude(x => x.IsActive&&x.CircularDetailId==circularDetailId, "ExaminationCenter").ToListAsync();
            List<SelectModel> selectModels = nonCadreExaminationCenter.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.ExaminationCenter.Name, x.ExaminationCenter.ExamCenterCode),
                Value = x.ExaminationCenter.ExaminationCenterId
            }).ToList();
            return selectModels;
        }

        public async Task<List<SelectModel>> GetExaminationCentersSelectModelByCircularId(int circularId)
        {
            List<CircularExamCenter> cadreExaminationCenter = await circularExamCenterRepository.FilterWithInclude(x => x.IsActive && x.CircularId == circularId, "ExaminationCenter").Distinct().ToListAsync();
            var examCenterDistinct = cadreExaminationCenter.Select(x =>new { x.ExaminationCenter.Name,x.ExaminationCenter.ExamCenterCode,x.ExaminationCenterId } ).Distinct().ToList();

            List<SelectModel> models = examCenterDistinct.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.ExamCenterCode),
                Value = x.ExaminationCenterId
            }).ToList();
            return models;
        }

        public bool Save(int circularId,long circularDetailId, List<CircularExamCenterModel> excList)
        {
            if (circularId > 0 && excList.Any())
            {

                circularExamCenterRepository.Delete(x => x.CircularId == circularId && (x.CircularDetailId == circularDetailId || circularDetailId == 0));
                List<CircularExamCenter> list = ObjectConverter<CircularExamCenterModel, CircularExamCenter>.ConvertList(excList).ToList();
                circularExamCenterRepository.SaveAll(list);
                actionLogService.SaveActionLog(list);
            }
            else
            {
                throw new InfinityInvalidDataException("Please Select exammination centre");
            }
            return true;
        }
    }
}
