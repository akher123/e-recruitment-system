using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infinity.Ers.ExceptionHelper;
using Infinity.Ers.Data;
using Infinity.Ers.ApplicationService.SeviceModels;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class PostGroupService : IPostGroupService
    {
        private readonly IErsBaseRepository<PostGroup> _postGroupRepository;
        private readonly IActionLogService actionLogService;
        public PostGroupService(IActionLogService actionLogService,IErsBaseRepository<PostGroup> postGroupRepository)
        {
            _postGroupRepository = postGroupRepository;
            this.actionLogService = actionLogService;
        }
        public List<PostGroupModel> GetPostGroups(int pageSize, int pageNumber, string searchText, out int total)
        {
            IQueryable<PostGroup> postGroups = _postGroupRepository.FilterWithInclude(x => x.IsActive
            && ((x.PgCode.Contains(searchText)
            || String.IsNullOrEmpty(searchText))
            || (x.PgName.Contains(searchText)
            || String.IsNullOrEmpty(searchText))), "CadreType");
            total = postGroups.Count();
            postGroups = postGroups.OrderBy(x => x.PgCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<PostGroupModel> models = ObjectConverter<PostGroup, PostGroupModel>.ConvertList(postGroups.ToList()).ToList();
            return models;
        }

        public async Task<PostGroupModel> GetPostGroup(int postGroupId)
        {
            if (postGroupId <= 0)
            {
                return new PostGroupModel();
            }
            PostGroup postGroup = await _postGroupRepository.FindOneAsync(x => x.PostGroupId == postGroupId);
            if (postGroup == null)
            {
                throw new InfinityNotFoundException("Post Group not found");
            }
            PostGroupModel model = ObjectConverter<PostGroup, PostGroupModel>.Convert(postGroup);
            return model;
        }


        public async Task<PostGroupModel> SavePostGroup(int postGroupId, PostGroupModel model)
        {
            bool isExist = await _postGroupRepository.ExistsAsync(x => (x.PgCode == model.PgCode || x.PgName == model.PgName) && x.PostGroupId != model.PostGroupId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Post group data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Post Group data missing");
            }
            PostGroup postGroup = ObjectConverter<PostGroupModel, PostGroup>.Convert(model);
            if (postGroupId > 0)
            {
                postGroup = await _postGroupRepository.FindOneAsync(x => x.PostGroupId == postGroupId);
                if (postGroup == null)
                {
                    throw new InfinityNotFoundException("Post group not found !");
                }
                postGroup.ModifiedDate = DateTime.Now;
                postGroup.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                postGroup.CreatedDate = DateTime.Now;
                postGroup.CreatedBy = model.CreatedBy;
                postGroup.IsActive = true;
            }
            postGroup.PgCode = model.PgCode;
            postGroup.PgName = model.PgName;
            postGroup.PgNameBangla = model.PgNameBangla;
            postGroup.CadreTypeId = model.CadreTypeId;
            postGroup.Description = model.Description;
           
            await _postGroupRepository.SaveAsync(postGroup);
            actionLogService.SaveActionLog(postGroup);
            model.PostGroupId = postGroup.PostGroupId;
            return model;
        }
        public async Task<bool> DeletePostGroup(int postGroupId)
        {

            if (postGroupId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            PostGroup postGroup = await _postGroupRepository.FindOneAsync(x => x.PostGroupId == postGroupId);
            if (postGroup == null)
            {
                throw new InfinityNotFoundException("Post Group not found");
            }
            else
            {
                
                return await _postGroupRepository.DeleteAsync(postGroup);
            }
        }

        public async Task<List<SelectModel>> GetPostgroupSelectModels()
        {
            IQueryable<PostGroup> queryble = _postGroupRepository.Where(x => x.IsActive);

            List<PostGroup> postGroups = await queryble.ToListAsync();
            return postGroups.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + "[{1}]", x.PgName, x.PgCode),
                Value = x.PostGroupId
            }).ToList();
        }


    }
}
