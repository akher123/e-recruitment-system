using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;
using System;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// CircularDetailsController API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.CircularDetails)]
    [EnableCors("*", "*", "*")]
    public class CircularDetailsController : BaseController
    {
        private readonly ICircularDetailService _circularDetailService;
        private readonly ICircularService _circularService;
        private readonly IPostService _postService;
        private readonly ICircularExamCenterService circularExamCenterService;
        /// <summary>
        /// CircularDetailsController constructor with ICircularDetailService
        /// </summary>
        /// <param name="circularExamCenterService">Instance of ICircularExamCenterService</param>
        /// <param name="circularDetailService">Instance of ICircularDetailService</param>
        /// <param name="circularService">Instance of ICircularService</param>
        /// <param name=" postService">Instance of IPostService</param>
        public CircularDetailsController(ICircularExamCenterService circularExamCenterService, ICircularDetailService circularDetailService, ICircularService circularService, IPostService postService)
        {
            this._circularDetailService = circularDetailService;
            this._circularService = circularService;
            this._postService = postService;
            this.circularExamCenterService = circularExamCenterService;
        }
        /// <summary>
        /// Get all CircularDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{circularDetail}],
        ///  total: total number of CircularDetail
        /// }
        /// </remarks>
        /// <param name="circularId">Represents circularId of a circular</param>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of CircularDetail object</returns>
        [HttpGet]
        [Route("get-circular-details")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCircularDetails(long circularId, int ps, int pn, string qs)
        {
            int total = 0;
            List<CircularDetailModel> circularDetails = _circularDetailService.GetCircularDetails(circularId, ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<CircularDetailModel>>()
            {
                Result = circularDetails,
                Total = total
            });
        }
        /// <summary>
        /// Get CircularDetail by Id 
        /// </summary>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <param name="circularId">circularId</param>
        /// <returns>Return a single instance of CircularDetail</returns>
        [HttpGet]
        [Route("get-circular-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircularDetail(long circularDetailId, int circularId)
        {
            CircularDetailModel circularDetail = await _circularDetailService.GetCircularDetail(circularDetailId);
            circularDetail.CircularId = circularId;
            return Ok(new ResponseMessage<CircularDetailModel>()
            {
                Result = circularDetail
            });
        }
        /// <summary>
        /// Save cadre CircularDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circularDetail} 
        /// }
        /// </remarks>
        /// <param name="model">CircularDetail</param>
        /// <returns>
        /// a single cadre CircularDetail object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-circular-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveCircularDetail([FromBody] CircularDetailModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<CircularDetailModel>
            {
                Result = await _circularDetailService.SaveCircularDetail(0, model)
            });
        }
        /// <summary>
        /// Get non-cadre CircularDetail by Id 
        /// </summary>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <param name="circularId">circularId</param>
        /// <returns>Return a single instance of non-cadre CircularDetail</returns>
        [HttpGet]
        [Route("get-non-cadre-circular-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetNonCadreCircularDetail(long circularDetailId, int circularId)
        {
            CircularDetailViewModel vm = new CircularDetailViewModel();
            vm.CircularDetail = await _circularDetailService.GetCircularDetail(circularDetailId);
            vm.CircularDetail.CircularId = circularId;
            vm.ExaminationCenters = _circularService.GetCircularExamCenters(0, circularDetailId);
            return Ok(new ResponseMessage<CircularDetailViewModel>()
            {
                Result = vm
            });
        }
        /// <summary>
        /// Save non-cadre CircularDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circularDetail} 
        /// }
        /// </remarks>
        /// <param name="model">CircularDetail</param>
        /// <returns>
        /// a single non-cadre CircularDetail object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-non-cadre-circular-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveNonCadreCircularDetail([FromBody] CircularDetailViewModel model)
        {
            model.CircularDetail.CreatedBy = base.UserId;
            var respon = await _circularDetailService.SaveCircularDetail(0, model.CircularDetail);
            List<CircularExamCenterModel> excList = model.ExaminationCenters.Where(x => x.IsActive).ToList().Select(x => new CircularExamCenterModel
            {
                CircularDetailId = respon.CircularDetailId,
                CircularId = respon.CircularId,
                ExaminationCenterId = x.ExaminationCenterId,
                ModifiedBy = model.CircularDetail.CreatedBy,
                ModifiedDate = DateTime.Now,
                CreatedBy = model.CircularDetail.CreatedBy,
                CreatedDate = DateTime.Now,
                IsActive = true,
            }).ToList();
            circularExamCenterService.Save(respon.CircularId, respon.CircularDetailId, excList);
            return Ok(new ResponseMessage<CircularDetailModel>
            {
                Result = respon
            });
        }
        /// <summary>
        /// Update cadre CircularDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circularDetail} 
        /// }
        /// </remarks>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <param name="model">CircularDetail</param>
        /// <returns>A newly created cadre CircularDetail</returns>
        /// <response code="201">Returns the updated CircularDetail</response>
        /// <response code="400">If the CircularDetail is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-circular-detail/{circularDetailId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateCircularDetail(long circularDetailId, [FromBody] CircularDetailModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<CircularDetailModel>
            {
                Result = await _circularDetailService.SaveCircularDetail(circularDetailId, model)
            });
        }
        /// <summary>
        /// Update non-cadre CircularDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circularDetail} 
        /// }
        /// </remarks>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <param name="model">CircularDetail</param>
        /// <returns>A newly created non-cadre CircularDetail</returns>
        /// <response code="201">Returns the updated non-cadre CircularDetail</response>
        /// <response code="400">If the non-cadre CircularDetail is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-non-cadre-circular-detail/{circularDetailId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateNonCadreCircularDetail(long circularDetailId, [FromBody] CircularDetailViewModel model)
        {
            model.CircularDetail.ModifiedBy = base.UserId;
            var respon = await _circularDetailService.SaveCircularDetail(circularDetailId, model.CircularDetail);
            List<CircularExamCenterModel> excList = model.ExaminationCenters.Where(x => x.IsActive).ToList().Select(x => new CircularExamCenterModel
            {
                CircularDetailId = respon.CircularDetailId,
                CircularId = respon.CircularId,
                ExaminationCenterId = x.ExaminationCenterId,
                IsActive = true,
                ModifiedBy = model.CircularDetail.ModifiedBy,
                ModifiedDate = DateTime.Now,
                CreatedBy = model.CircularDetail.ModifiedBy,
                CreatedDate = DateTime.Now
            }).ToList();
            circularExamCenterService.Save(respon.CircularId, respon.CircularDetailId, excList);
            return Ok(new ResponseMessage<CircularDetailModel>
            {
                Result = respon
            });
        }

        /// <summary>
        /// Delete a CircularDetail
        /// </summary>
        /// <param name="circularDetailId">circularDetailId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>

        [HttpDelete]
        [Route("delete-circular-detail/{circularDetailId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteCircularDetail(long circularDetailId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _circularDetailService.DeleteCircularDetail(circularDetailId)
            });
        }
        [HttpGet]
        [Route("filter-non-posts")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> FilterPosts(string searchStr)
        {
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = await _postService.FilterPosts(searchStr, (int)CircularType.NonCadre)
            });
        }
        /// <summary>
        /// Get cadre post by search key
        /// </summary>
        /// <param name="searchStr">Search key</param>
        /// <returns>Return list  of cadre post</returns>
        [HttpGet]
        [Route("filter-cadre-posts")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> FilterCadrePosts(string searchStr)
        {
            return Ok(new ResponseMessage<List<SelectModel>>()
            {
                Result = await _postService.FilterPosts(searchStr, (int)CircularType.Cadre)
            });
        }


    }
}
