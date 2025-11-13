using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class SubjectService : ISubjectService
    {
        private readonly IErsBaseRepository<Subject> _subjectRepository;
        private readonly IErsBaseRepository<Examination> _examinationRepository;
        private readonly IErsBaseRepository<ExamSubject> _examSubjectRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public SubjectService(IActionLogService actionLogService,IErsBaseRepository<Subject> subjectRepository, IErsBaseRepository<Examination> examinationRepository, IErsBaseRepository<ExamSubject> examSubjectRepository)
        {
            _subjectRepository = subjectRepository;
            _examinationRepository = examinationRepository;
            _examSubjectRepository = examSubjectRepository;
            appCache = new CachingService();
            this.actionLogService = actionLogService;
        }
        
        public List<SubjectModel> GetSubjects(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Subject> queryable = _subjectRepository
               .FilterWithInclude(x => x.IsActive && (x.Name.Contains(searchText)|| String.IsNullOrEmpty(searchText)|| x.SubjectCode.Contains(searchText)));
            total = queryable.Count();
            queryable = queryable.OrderBy(x => x.SubjectCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<SubjectModel> models = ObjectConverter<Subject, SubjectModel>.ConvertList(queryable.ToList()).ToList();
            return models;
        }

        public async Task<SubjectModel> GetSubject(int subjectId)
        {
            if (subjectId <= 0)
            {
                return new SubjectModel();
            }
            Subject subject = await _subjectRepository.FindOneAsync(x => x.SubjectId == subjectId);
            if (subject == null)
            {
                throw new InfinityNotFoundException("Subject not found");
            }
            SubjectModel model = ObjectConverter<Subject, SubjectModel>.Convert(subject);
            return model;
        }

        public async Task<SubjectModel> SaveSubject(int subjectId, SubjectModel model)
        {
            bool isExist = await _subjectRepository.ExistsAsync(x => (x.SubjectCode == model.SubjectCode || x.Name == model.Name) && x.SubjectId != model.SubjectId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Subject data already exist !");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Subject data missing");
            }
            Subject subject = ObjectConverter<SubjectModel, Subject>.Convert(model);
            if (subjectId > 0)
            {
                subject = await _subjectRepository.FindOneAsync(x => x.SubjectId == subjectId);
                if (subject == null)
                {
                    throw new InfinityNotFoundException("Subject not found!");
                }
                subject.ModifiedDate = DateTime.Now;
                subject.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                subject.CreatedDate = DateTime.Now;
                subject.CreatedBy = model.CreatedBy;
                subject.IsActive = true;
            }
            subject.SubjectCode = model.SubjectCode;
            subject.WrittenSubjectCode = model.WrittenSubjectCode;
            subject.Name = model.Name;
            subject.Description = model.Description;
            appCache.Remove(DataCashe.Subject_Get_Subject_Select_Models);
            await _subjectRepository.SaveAsync(subject);
            actionLogService.SaveActionLog(subject);
            model.SubjectId = subject.SubjectId;
            return model;
        }

        public async Task<bool> DeleteSubject(int subjectId)
        {
            if (subjectId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Subject subject = await _subjectRepository.FindOneAsync(x => x.SubjectId == subjectId);
            if (subject == null)
            {
                throw new InfinityNotFoundException("Subject not found");
            }
            else
            {
                return await _subjectRepository.DeleteAsync(subject);
            }
        }

        public async Task<List<SelectModel>> FilterSubjects(string searchStr)
        {
            IQueryable<Subject> queryable = _subjectRepository
               .Where(x => x.IsActive
               && ((x.Name.Contains(searchStr)
               || String.IsNullOrEmpty(searchStr))
               || (x.SubjectCode.Contains(searchStr)
               || String.IsNullOrEmpty(searchStr))));
            queryable = queryable.OrderBy(x => x.SubjectCode).Take(10);

            List<Subject> subjects =await queryable.ToListAsync();
            List<SelectModel> subjeSelectModels = subjects.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.SubjectCode),
                Value = x.SubjectId
            }).ToList();
           return subjeSelectModels;
        }

        public async Task<List<SelectModel>> GetSubjectsSelectModelByExamination(int examinationId)
        {
            IQueryable<Subject> query = _examSubjectRepository.FilterWithInclude(x => x.IsActive && x.ExaminationId == examinationId, "Subject").Select(x => x.Subject);
            List<Subject> subjects = await query.OrderBy(x => x.SubjectCode).ToListAsync();
            List<SelectModel> subjectSelectModels = subjects.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.SubjectCode),
                Value = x.SubjectId
            }).ToList();

            return subjectSelectModels;
        }
    }
}
