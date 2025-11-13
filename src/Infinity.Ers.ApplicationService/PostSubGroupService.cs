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
    public class PostSubGroupService : IPostSubGroupService
    {
        private readonly IErsBaseRepository<PostSubGroup> postSubGroupRepository;
        private readonly IActionLogService actionLogService;
        public PostSubGroupService(IActionLogService actionLogService,IErsBaseRepository<PostSubGroup> postSubGroupRepository)
        {
            this.postSubGroupRepository = postSubGroupRepository;
            this.actionLogService = actionLogService;
        }

        public List<PostSubGroupModel> GetPostSubGroups(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<PostSubGroup> postSubGroups = postSubGroupRepository.FilterWithInclude(x => x.IsActive
            && ((x.PsgCode.Contains(searchText)
            || String.IsNullOrEmpty(searchText))
            || (x.PsgName.Contains(searchText)
            || String.IsNullOrEmpty(searchText))), "PostGroup");
            total = postSubGroups.Count();
            postSubGroups = postSubGroups.OrderBy(x => x.PostGroupId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<PostSubGroupModel> models = ObjectConverter<PostSubGroup, PostSubGroupModel>.ConvertList(postSubGroups.ToList()).ToList();
            return models;
        }
        public async Task<PostSubGroupModel> GetPostSubGroup(int postSubGroupId)
        {
            if (postSubGroupId <= 0)
            {
                return new PostSubGroupModel();
            }
            PostSubGroup postSubGroup = await postSubGroupRepository.FindOneAsync(x => x.PostSubGroupId == postSubGroupId);
            if (postSubGroup == null)
            {
                throw new InfinityNotFoundException("Post Sub Group not found");
            }
            PostSubGroupModel model = ObjectConverter<PostSubGroup, PostSubGroupModel>.Convert(postSubGroup);
            return model;
        }
        public async Task<PostSubGroupModel> SavePostSubGroup(int postSubGroupId, PostSubGroupModel model)
        {
            bool isExist = await postSubGroupRepository.ExistsAsync(x =>(x.PostGroupId==model.PostGroupId) && (x.PsgCode == model.PsgCode || x.PsgName == model.PsgName) && x.PostSubGroupId != model.PostSubGroupId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Post sub group data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Post Sub Group data missing");
            }
            PostSubGroup postSubGroup = ObjectConverter<PostSubGroupModel, PostSubGroup>.Convert(model);
            if (postSubGroupId > 0)
            {
                postSubGroup = await postSubGroupRepository.FindOneAsync(x => x.PostSubGroupId == postSubGroupId);
                if (postSubGroup == null)
                {
                    throw new InfinityNotFoundException("Post group not found !");
                }
                postSubGroup.ModifiedDate = DateTime.Now;
                postSubGroup.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                postSubGroup.CreatedDate = DateTime.Now;
                postSubGroup.CreatedBy = model.CreatedBy;
                postSubGroup.IsActive = true;
            }
            postSubGroup.PsgCode = model.PsgCode;
            postSubGroup.PsgName = model.PsgName;
            postSubGroup.PsgNameBangla = model.PsgNameBangla;
            postSubGroup.PostGroupId = model.PostGroupId;
            await postSubGroupRepository.SaveAsync(postSubGroup);
            actionLogService.SaveActionLog(postSubGroup);
            model.PostSubGroupId = postSubGroup.PostSubGroupId;
            return model;
        }

        public async Task<bool> DeletePostSubGroup(int postSubGroupId)
        {
            if (postSubGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            PostSubGroup postSubGroup = await postSubGroupRepository.FindOneAsync(x => x.PostSubGroupId == postSubGroupId);
            if (postSubGroup == null)
            {
                throw new InfinityNotFoundException("Post Sub Group not found");
            }
            else
            {
                return await postSubGroupRepository.DeleteAsync(postSubGroup);
            }
        }

        public async Task<List<SelectModel>> GetPostSubGroupSelectModels(int psotGroupId)
        {
            IQueryable<PostSubGroup> queryable =  postSubGroupRepository.Where(x => x.PostGroupId == psotGroupId);
            List<PostSubGroup> postSubGroups = await queryable.ToListAsync();
            return postSubGroups.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + "[{1}]", x.PsgName, x.PsgCode),
                Value = x.PostSubGroupId
            }).ToList();
        }
    }
}
