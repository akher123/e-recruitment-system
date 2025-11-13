using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;

namespace Infinity.Ers.ApplicationService
{
    public class PostSubjectService : IPostSubjectService
    {
        private readonly ErsBaseRepository<PostSubject> _postSubjectRepositpry;
        private readonly ErsBaseRepository<Subject> _subjectRepository;
        private readonly ErsBaseRepository<ExamSubject> _examSubjectRepository;
        private readonly IActionLogService actionLogService;
        public PostSubjectService(IActionLogService actionLogService,ErsBaseRepository<PostSubject> postSubjectRepositpry, ErsBaseRepository<Subject> subjectRepository, ErsBaseRepository<ExamSubject> examSubjectRepository)
        {
            _postSubjectRepositpry = postSubjectRepositpry;
            _subjectRepository = subjectRepository;
            _examSubjectRepository = examSubjectRepository;
            this.actionLogService = actionLogService;
        }

        public List<PostSubjectModel> GetPostSubjects(int pageSize, int pageNumber, string searchText, int postId, out int total)
        {
            IQueryable<PostSubject> postSubjects = _postSubjectRepositpry
           .FilterWithInclude(x => x.IsActive && x.PostId == postId
           && ((x.Subject.Name.Contains(searchText)
           || String.IsNullOrEmpty(searchText))
           || (x.Subject.SubjectCode.Contains(searchText)
           || String.IsNullOrEmpty(searchText))), "Subject", "Post");
            total = postSubjects.Count();
            total = postSubjects.Count();
            postSubjects = postSubjects.OrderBy(x => x.Subject.Name).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<PostSubjectModel> models = ObjectConverter<PostSubject, PostSubjectModel>.ConvertList(postSubjects.ToList()).ToList();
            return models;
        }

        public async Task<PostSubjectModel> GetPostSubject(int postSubjectId)
        {
            if (postSubjectId <= 0)
            {
                return new PostSubjectModel();
            }
            PostSubject postSubject = await _postSubjectRepositpry.FindOneAsync(x => x.PostSubjectId == postSubjectId, new List<string> { "Subject" });

            if (postSubject == null)
            {
                throw new InfinityNotFoundException("PostSubject not found!");
            }
            PostSubjectModel model = ObjectConverter<PostSubject, PostSubjectModel>.Convert(postSubject);
            return model;
        }

        public async Task<PostSubjectModel> SavePostSubject(int postSubjectId, PostSubjectModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("PostSubject data missing!");
            }
            if (model.SubjectId <= 0)
            {
                throw new InfinityArgumentMissingException("Subject is  missing!");
            }
            if (model.PostId <= 0)
            {
                throw new InfinityArgumentMissingException("Post is  missing!");
            }

            bool exit = _postSubjectRepositpry.Exists(x => x.PostId == model.PostId && x.SubjectId == model.SubjectId && x.PostSubjectId != model.PostSubjectId);
            if (exit)
            {
                throw new InfinityDatabaseException("Subject already exist in this post");
            }

            PostSubject postSubject = ObjectConverter<PostSubjectModel, PostSubject>.Convert(model);

            Subject subject = await _subjectRepository.FindOneAsync(x => x.SubjectId == model.SubjectId);


            if (postSubjectId > 0)
            {
                postSubject = await _postSubjectRepositpry.FindOneAsync(x => x.PostSubjectId == postSubjectId);
                if (postSubject == null)
                {
                    throw new InfinityNotFoundException("PostSubject not found!");
                }
                postSubject.ModifiedDate = DateTime.Now;
                postSubject.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                postSubject.CreatedBy = model.CreatedBy;
                postSubject.CreatedDate = DateTime.Now;
                postSubject.IsActive = true;
            }

            postSubject.PostId = model.PostId;
            postSubject.SubjectId = model.SubjectId;
            postSubject.Description = model.Description ?? "--";

            await _postSubjectRepositpry.SaveAsync(postSubject);
            actionLogService.SaveActionLog(postSubject);
            model.PostSubjectId = postSubject.PostSubjectId;
            return model;

        }

        public async Task<bool> DeletePostSubject(int postSubjectId)
        {
            if (postSubjectId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            PostSubject postSubject = await _postSubjectRepositpry.FindOneAsync(x => x.PostSubjectId == postSubjectId);
            if (postSubject == null)
            {
                throw new InfinityNotFoundException("PostSubject not found!");
            }
            else
            {
                return await _postSubjectRepositpry.DeleteAsync(postSubject);
            }
        }
    }
}
