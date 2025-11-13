using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class PostService : IPostService
    {
        private readonly IErsBaseRepository<Post> _postRepository;
        private readonly IErsBaseRepository<PostSubject> postSubjectRepository;
        private readonly IActionLogService actionLogService;
        public PostService(IErsBaseRepository<PostSubject> postSubjectRepository, IActionLogService actionLogService, IErsBaseRepository<Post> postRepository)
        {
            this._postRepository = postRepository;
            this.actionLogService = actionLogService;
            this.postSubjectRepository = postSubjectRepository;
        }
        public List<PostModel> GetPosts(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<Post> posts = _postRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.PostName.Contains(searchText)
                || String.IsNullOrEmpty(searchText))
                || (x.PostCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))), "PostSubGroup.PostGroup");
            total = posts.Count();
            posts = posts.OrderBy(x => x.PostSubGroup.PostGroupId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<PostModel> models = ObjectConverter<Post, PostModel>.ConvertList(posts.ToList()).ToList();
            return models;
        }
        public async Task<PostModel> GetPost(int postId)
        {
            if (postId == 0)
            {
                return new PostModel();
            }
            Post post = await _postRepository.FindOneAsync(x => x.PostId == postId, new List<string>() { "PostSubGroup.PostGroup" });
            if (post == null)
            {
                throw new InfinityNotFoundException("Post not found");
            }
            PostModel model = ObjectConverter<Post, PostModel>.Convert(post);
            return model;
        }

        public async Task<PostModel> SavePost(int postId, PostModel model)
        {
            Post oldPost = await _postRepository.FindOneAsync(x => x.PostId == model.PostId);
            if (oldPost != null)
            {
                if ((oldPost.PostSubGroupId == model.PostSubGroupId) && (oldPost.PostCode == model.PostCode || oldPost.PostName == model.PostName) && (oldPost.PostId != model.PostId) && (model.PostCode != "610" || model.PostCode != "620"))
                {
                    throw new InfinityInvalidDataException("Upazila data already exist !");
                }
            }


            //bool isExist = await _postRepository.ExistsAsync(x => (x.PostSubGroupId == model.PostSubGroupId) && (x.PostCode == model.PostCode || x.PostName == model.PostName) && (x.PostId != model.PostId) && (model.PostCode != "610" || model.PostCode != "620"));
            //if (isExist)
            //{
            //    throw new InfinityInvalidDataException("Post data already exist !");
            //}
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Post data missing");
            }
            Post post = ObjectConverter<PostModel, Post>.Convert(model);
            if (postId > 0)
            {
                post = await _postRepository.FindOneAsync(x => x.PostId == postId);
                if (post == null)
                {
                    throw new InfinityNotFoundException("Post not found !");
                }
                post.ModifiedDate = DateTime.Now;
                post.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                post.CreatedDate = DateTime.Now;
                post.CreateBy = model.CreateBy;
                post.IsActive = true;
            }
            post.PostName = model.PostName;
            post.PostNameBan = model.PostNameBan;
            post.PostCode = model.PostCode;
            post.SerialCode = model.SerialCode;
            post.AgeLimitFrom = model.AgeLimitFrom;
            post.AgeLimitTo = model.AgeLimitTo;
            post.GradeId = model.GradeId;
            post.Quata = model.Quata;
            post.MinorityQuata = model.MinorityQuata;
            post.PostSubGroupId = model.PostSubGroupId;
            await _postRepository.SaveAsync(post);
            model.PostId = post.PostId;
            return model;
        }

        public async Task<bool> DeletePost(int postId)
        {

            if (postId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Post post = await _postRepository.FindOneAsync(x => x.PostId == postId);
            if (post == null)
            {
                throw new InfinityNotFoundException("Post not found");
            }
            else
            {
              IQueryable<PostSubject> postSubjects=  postSubjectRepository.Where(x => x.PostId == postId).AsQueryable();
                if (postSubjects.Count()>0)
                {
                    throw new InfinityInvalidDataException("Please delete post related subject first !");
                }
                return await _postRepository.DeleteAsync(post);
            }
        }

        public PostModel GetPostById(int postId)
        {
            if (postId == 0)
            {
                return new PostModel();
            }
            Post post = _postRepository.FindOne(x => x.PostId == postId, new List<string>() { "PostSubGroup.PostGroup" });
            if (post == null)
            {
                throw new InfinityNotFoundException("Post not found");
            }
            PostModel model = ObjectConverter<Post, PostModel>.Convert(post);
            return model;
        }

        public async Task<List<SelectModel>> FilterPosts(string searchStr, int circularType)
        {
            IQueryable<Post> queryable = _postRepository
              .FilterWithInclude(x => x.IsActive && x.PostSubGroup.PostGroup.CadreType.CircularTypeId == circularType
              && ((x.PostName.Contains(searchStr)
              || String.IsNullOrEmpty(searchStr))
              || (x.PostCode.Contains(searchStr)
              || String.IsNullOrEmpty(searchStr))), "PostSubGroup.PostGroup.CadreType");
            queryable = queryable.OrderBy(x => x.PostCode).Take(10);

            List<Post> posts = await queryable.ToListAsync();
            List<SelectModel> postsModels = posts.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.PostName, x.PostCode),
                Value = x.PostId
            }).ToList();
            return postsModels;
        }
    }
}
