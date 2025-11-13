using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class ExaminationCenterService: IExaminationCenterService
    {

        private readonly ErsBaseRepository<ExaminationCenter> examinationCentreRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public ExaminationCenterService(IActionLogService actionLogService,ErsBaseRepository<ExaminationCenter> examinationCentreRepository)
        {
            this.examinationCentreRepository = examinationCentreRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }


        public List<ExaminationCenterModel> GetExaminationCenters(int pageSize, int pageNumber,string searchText, out int total)
        {
            IQueryable<ExaminationCenter> examtCenters = examinationCentreRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText)
                || String.IsNullOrEmpty(searchText))
                || (x.ExamCenterCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = examtCenters.Count();
            examtCenters = examtCenters.OrderBy(x => x.ExaminationCenterId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<ExaminationCenterModel> models = ObjectConverter<ExaminationCenter, ExaminationCenterModel>.ConvertList(examtCenters.ToList()).ToList();
            return models;
        }

        public async Task<ExaminationCenterModel> GetExaminationCenter(int examinationCenterId)
        {
            if (examinationCenterId <= 0)
            {
                return new ExaminationCenterModel();
            }
            ExaminationCenter examtCenter = await examinationCentreRepository.FindOneAsync(x => x.ExaminationCenterId == examinationCenterId);
            if (examtCenter == null)
            {
                throw new InfinityNotFoundException("Examination Center not found");
            }
            ExaminationCenterModel model = ObjectConverter<ExaminationCenter, ExaminationCenterModel>.Convert(examtCenter);
            return model;
        }


        public async Task<ExaminationCenterModel> SaveExaminationCenter(int examinationCenterId, ExaminationCenterModel model)
        {
            bool isExist = await examinationCentreRepository.ExistsAsync(x => (x.ExamCenterCode == model.ExamCenterCode || x.Name == model.Name) && x.ExaminationCenterId != model.ExaminationCenterId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Examination Center data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Examination Center data missing");
            }
            ExaminationCenter examinationCenter = ObjectConverter<ExaminationCenterModel, ExaminationCenter>.Convert(model);
            if (examinationCenterId > 0)
            {
                examinationCenter = await examinationCentreRepository.FindOneAsync(x => x.ExaminationCenterId == examinationCenterId);
                if (examinationCenter == null)
                {
                    throw new InfinityNotFoundException("Examination Center not found !");
                }
                examinationCenter.ModifiedDate = DateTime.Now;
                examinationCenter.ModifiedBy = model.CreatedBy;
                examinationCenter.RegNumberFrom = model.RegNumberFrom;
                examinationCenter.RegNumberTo = model.RegNumberTo;
            }
            else
            {
                examinationCenter.CreatedDate = DateTime.Now;
                examinationCenter.ModifiedDate = DateTime.Now;
                examinationCenter.ModifiedBy = model.ModifiedBy;
                examinationCenter.IsActive = true;
            }
            examinationCenter.ExamCenterCode = model.ExamCenterCode;
            examinationCenter.Name = model.Name;
            appCache.Remove(DataCashe.Examination_Center_Get_Examination_Center_Select_Models);
            await examinationCentreRepository.SaveAsync(examinationCenter);
            actionLogService.SaveActionLog(examinationCenter);
            model.ExaminationCenterId = examinationCenter.ExaminationCenterId;
            return model;
        }
        public async Task<bool> DeleteExaminationCenter(int examinationCenterId)
        {

            if (examinationCenterId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            ExaminationCenter examinationCenter = await examinationCentreRepository.FindOneAsync(x => x.ExaminationCenterId == examinationCenterId);
            if (examinationCenter == null)
            {
                throw new InfinityNotFoundException("Examination Center not found");
            }
            else
            {
                appCache.Remove(DataCashe.Examination_Center_Get_Examination_Center_Select_Models);
                return await examinationCentreRepository.DeleteAsync(examinationCenter);
            }
        }
        public async Task<List<SelectModel>> GetExaminationCentersSelectModel()
        {
            IQueryable<ExaminationCenter> queryable = examinationCentreRepository.Where(x => x.IsActive);
            List<ExaminationCenter> examinationCenters = await appCache.GetOrAddAsync(DataCashe.Examination_Center_Get_Examination_Center_Select_Models, () => queryable.ToListAsync());
            List<SelectModel> subjeSelectModels = examinationCenters.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.ExamCenterCode),
                Value = x.ExamCenterCode
            }).ToList();
            return subjeSelectModels;
        }
    }
}
