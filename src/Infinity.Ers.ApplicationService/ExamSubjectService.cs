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
    public class ExamSubjectService : IExamSubjectService
    {
        private readonly ErsBaseRepository<ExamSubject> _examSubjectRepository;
        private readonly IActionLogService actionLogService;
        public ExamSubjectService(IActionLogService actionLogService,ErsBaseRepository<ExamSubject> examSubjectRepository)
        {
            _examSubjectRepository = examSubjectRepository;
            this.actionLogService = actionLogService;
        }


        public List<ExamSubjectModel> GetExamSubjects(int ps, int pn, string qs, out int total)
        {
            IQueryable<ExamSubject> queryable = _examSubjectRepository.FilterWithInclude(x => x.IsActive, "Subject", "Examination.ExamCategory");
            total = queryable.Count();
            queryable = queryable.OrderBy(x => x.ExaminationId).Skip((pn - 1) * ps).Take(ps);
            List<ExamSubjectModel> models = ObjectConverter<ExamSubject, ExamSubjectModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }

        public async Task<ExamSubjectModel> GetExamSubject(int examSubjectId)
        {
            if (examSubjectId <= 0)
            {
                return new ExamSubjectModel();
            }
            ExamSubject examSubject = await _examSubjectRepository.FindOneAsync(x => x.ExamSubjectId == examSubjectId, new List<string>() { "Subject", "Examination" });

            if (examSubject == null)
            {
                throw new InfinityNotFoundException("ExamSubject not found!");
            }
            ExamSubjectModel model = ObjectConverter<ExamSubject, ExamSubjectModel>.Convert(examSubject);
            return model;
        }

        public async Task<ExamSubjectModel> SaveExamSubject(int examSubjectId, ExamSubjectModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("ExamSubject data missing!");
            }
            bool isExist = _examSubjectRepository.Exists(x => x.ExamSubjectId != model.ExamSubjectId && (x.ExaminationId == model.ExaminationId && x.SubjectId == model.SubjectId));
            if (isExist)
            {
                throw new InfinityInvalidDataException("Exam Subject already Exists !");
            }

            ExamSubject examSubject = ObjectConverter<ExamSubjectModel, ExamSubject>.Convert(model);

            if (examSubjectId > 0)
            {
                examSubject = await _examSubjectRepository.FindOneAsync(x => x.ExamSubjectId == examSubjectId);
                if (examSubject == null)
                {
                    throw new InfinityNotFoundException("ExamSubject not found!");
                }
                examSubject.ModifiedDate = DateTime.Now;
                examSubject.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                examSubject.CreatedBy = model.CreatedBy;
                examSubject.CreatedDate = DateTime.Now;
                examSubject.IsActive = true;
            }
            examSubject.ExaminationId = model.ExaminationId;
            examSubject.SubjectId = model.SubjectId;
            await _examSubjectRepository.SaveAsync(examSubject);
            actionLogService.SaveActionLog(examSubject);
            model.ExamSubjectId = examSubject.ExamSubjectId;
            return model;
        }

        public async Task<bool> DeleteExamSubject(int examSubjectId)
        {
            if (examSubjectId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            ExamSubject examSubject = await _examSubjectRepository.FindOneAsync(x => x.ExamSubjectId == examSubjectId);
            if (examSubject == null)
            {
                throw new InfinityNotFoundException("ExamSubject not found!");
            }
            else
            {
                return await _examSubjectRepository.DeleteAsync(examSubject);
            }
        }
    }
}
