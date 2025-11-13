using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace Infinity.Ers.ApplicationService
{
    public class CircularDetailService : ICircularDetailService
    {
        private readonly IErsBaseRepository<CircularDetail> _circularDetailRepository;
        private readonly IErsBaseRepository<Circular> _circularRepository;
        private readonly IErsBaseRepository<Post> _postRepository;
        private readonly IErsBaseRepository<CadreType> _cadreTypeRepository;
        private readonly IErsBaseRepository<PostSubject> _postSubjectRepository;
        private readonly IErsBaseRepository<CircularDetailSubject> _circularDetailSubjectRepository;
        private readonly IErsBaseRepository<ApplicantEligiblePost> _applicantEligiblePostRepository;
        private readonly IActionLogService actionLogService;
        public CircularDetailService(IActionLogService actionLogService,IErsBaseRepository<Circular> circularRepository, IErsBaseRepository<ApplicantEligiblePost> applicantEligiblePostRepository, IErsBaseRepository<CircularDetail> circularDetailRepository, IErsBaseRepository<Post> postRepository, IErsBaseRepository<PostSubject> postSubjectRepository,
            IErsBaseRepository<CircularDetailSubject> circularDetailSubjectRepository, IErsBaseRepository<CadreType> cadreTypeRepository)
        {
            this.actionLogService = actionLogService;
            _circularRepository = circularRepository;
            _applicantEligiblePostRepository = applicantEligiblePostRepository;
            _postRepository = postRepository;
            _circularDetailRepository = circularDetailRepository;
            _postSubjectRepository = postSubjectRepository;
            _circularDetailSubjectRepository = circularDetailSubjectRepository;
            _cadreTypeRepository = cadreTypeRepository;

        }
        public List<CircularDetailModel> GetCircularDetails(long circularId, int ps, int pn, string qs, out int total)
        {
            IQueryable<CircularDetail> circularDetails = _circularDetailRepository
                        .FilterWithInclude(x => x.IsActive && x.CircularId == circularId
                        && ((x.RefNo.Contains(qs)
                        || String.IsNullOrEmpty(qs))
                        || (x.Post.PostCode.Contains(qs)
                        || String.IsNullOrEmpty(qs))), "Circular", "Post");
            total = circularDetails.Count();
            circularDetails = circularDetails.OrderBy(x => x.CircularDetailId).Skip((pn - 1) * ps).Take(ps);
            List<CircularDetailModel> models = ObjectConverter<CircularDetail, CircularDetailModel>.ConvertList(circularDetails.ToList()).ToList();
            return models;
        }
        public List<CircularDetailModel> GetCircularDetails(long circularId)
        {
            IQueryable<CircularDetail> circularDetails = _circularDetailRepository.FilterWithInclude(x => x.CircularId == circularId, "Circular");
            List<CircularDetailModel> models = ObjectConverter<CircularDetail, CircularDetailModel>.ConvertList(circularDetails.ToList()).ToList();
            return models;
        }

        public async Task<CircularDetailModel> GetCircularDetail(long circularDetailId)
        {
            if (circularDetailId == 0)
            {
                return new CircularDetailModel();
            }
            CircularDetail circularDetail = await _circularDetailRepository.FindOneAsync(x => x.CircularDetailId == circularDetailId, new List<string> { "Post" });
            if (circularDetail == null)
            {
                throw new InfinityNotFoundException("Circular Detail not found");
            }
            CircularDetailModel model = ObjectConverter<CircularDetail, CircularDetailModel>.Convert(circularDetail);
            return model;
        }

        public async Task<CircularDetailModel> SaveCircularDetail(long circularDetailId, CircularDetailModel model)
        {
            if (model == null)
            {
                throw new InfinityArgumentMissingException("Circular detail data missing");
            }
            bool isExist = _circularDetailRepository.Exists(x => x.PostId == model.PostId && x.CircularId == model.CircularId && x.CircularDetailId != model.CircularDetailId);
            if (isExist)
            {
                throw new InfinityNotFoundException("Post already exist in this circular!");
            }

            CircularDetail circularDetail = ObjectConverter<CircularDetailModel, CircularDetail>.Convert(model);
            Post post = _postRepository.FindOne(x => x.PostId == model.PostId);

            if (post == null)
            {
                throw new InfinityNotFoundException("Post Info not found !");
            }
            List<PostSubject> postSubjects = _postSubjectRepository.FilterWithInclude(x => x.PostId == model.PostId, "Subject").ToList();
            if (!postSubjects.Any())
            {
                throw new InfinityNotFoundException("Subject not assigned for this post!");
            }
            List<CircularDetailSubject> cicularDetailSubjects = postSubjects.Select(x => new CircularDetailSubject()
            {
                SubjectId = x.SubjectId,
                SubjectCode = x.Subject.SubjectCode,
                WrittenSubjectCode = x.Subject.WrittenSubjectCode,
                Name = x.Subject.Name,

            }).ToList();
            if (circularDetailId > 0)
            {
                circularDetail = await _circularDetailRepository.FindOneAsync(x => x.CircularDetailId == circularDetailId);
                if (circularDetail == null)
                {
                    throw new InfinityNotFoundException("Circular Info not found !");
                }
                circularDetail.ModifiedBy = model.ModifiedBy;
                circularDetail.ModifiedDate = model.ModifiedDate;
                DeleteCircularDetailSubjects(circularDetailId);
            }
            else
            {
                circularDetail.CreatedBy = model.CreatedBy;
                circularDetail.CreatedDate = DateTime.Now;
                circularDetail.IsActive = true;
            }
            model.CircularId = circularDetail.CircularId;
            circularDetail.RefNo = model.RefNo;
            circularDetail.Description = model.Description;
            circularDetail.NumberOfPost = model.NumberOfPost;
            circularDetail.PostId = model.PostId;
            circularDetail.GeneralFee = model.GeneralFee;
            circularDetail.SpecialFee = model.SpecialFee;
            circularDetail.AgeLimitFrom = post.AgeLimitFrom;
            circularDetail.AgeLimitTo = post.AgeLimitTo;
            circularDetail.Quata = post.Quata;
            circularDetail.MinorityQuata = post.MinorityQuata;
            circularDetail.CircularDetailSubjects = cicularDetailSubjects;
            await _circularDetailRepository.SaveAsync(circularDetail);
            actionLogService.SaveActionLog(circularDetail);
            model.CircularDetailId = circularDetail.CircularDetailId;
            return model;
        }


        public async Task<bool> DeleteCircularDetail(long circularDetailId)
        {
            if (circularDetailId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            bool deleted = false;
            CircularDetail circularDtail = await _circularDetailRepository.FindOneAsync(x => x.CircularDetailId == circularDetailId);
            string published = XStatus.P.ToString();
            bool isPublished = await _circularRepository.ExistsAsync(x => x.CircularId == circularDtail.CircularId && x.ProcessCode == published);
            if (isPublished)
            {
                throw new InfinityNotFoundException("The Circular is already published !");
            }
            if (circularDtail == null)
            {
                throw new InfinityNotFoundException("Circular Detail not found");
            }
            else
            {
                _circularDetailSubjectRepository.Delete(x => x.CircularDetailId == circularDetailId);
                _applicantEligiblePostRepository.Delete(x => x.CircularDetailId == circularDetailId);
                deleted = await _circularDetailRepository.DeleteAsync(circularDtail);
            }

            return deleted;


        }

        private int DeleteCircularDetailSubjects(long circularDetailId)
        {
            return _circularDetailSubjectRepository.Delete(x => x.CircularDetailId == circularDetailId);
        }

        public async Task<List<SelectModel>> GetCircularDetailSelectModelByCircular(int circularId)
        {
            Circular circular = await _circularRepository.FindOneAsync(x => x.CircularId == circularId);
            if (circular.CircularType == 1)
            {
                List<SelectModel> models = new List<SelectModel>();
                //SelectModel selectModel = new SelectModel()
                //{
                //    Text = "Cadre",
                //    Value = 0
                //};
                //models.Add(selectModel);
                return models;

            }
            IQueryable<CircularDetail> queryable = _circularDetailRepository.FilterWithInclude(x => x.CircularId == circularId, "Post");
            List<CircularDetail> circularDetails = await queryable.ToListAsync();
            List<SelectModel> selectModels = circularDetails.Select(x => new SelectModel()
            {
                Text = String.Format("{0}", x.Post.PostName),
                Value = x.CircularDetailId
            }).ToList();
            return selectModels;

        }
        
    }
}
