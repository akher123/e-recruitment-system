using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// NoticeGroup API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.NoticeGroups)]
    [EnableCors("*", "*", "*")]
    public  class NoticeGroupsController:BaseController
    {
        private readonly INoticeGroupService noticeGroupService;
        /// <summary>
        /// NoticeGroupsController constructor with INoticeGroupService
        /// </summary>
        /// <param name="noticeGroupService">Instance of INoticeGroupService</param>
        public NoticeGroupsController(INoticeGroupService noticeGroupService)
        {
            this.noticeGroupService = noticeGroupService;
        }

        /// <summary>
        /// Get all NoticeGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{noticeGroup}],
        ///  total: total number of NoticeGroup
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of NoticeGroup object</returns>
        [HttpGet]
        [Route("get-notice-groups")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetNoticeGroups(int ps, int pn, string qs)
        {
            int total = 0;
            List<NoticeGroupModel> models = noticeGroupService.GetNoticeGroups(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<NoticeGroupModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get NoticeGroup by Id 
        /// </summary>
        /// <param name="noticeGroupId">noticeGroupId</param>
        /// <returns>Return a single instance of NoticeGroup</returns>
        [HttpGet]
        [Route("get-notice-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetNoticeGroup(int noticeGroupId)
        {
            NoticeGroupModel model = await noticeGroupService.GetNoticeGroup(noticeGroupId);
            return Ok(new ResponseMessage<NoticeGroupModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save NoticeGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeGroup} 
        /// }
        /// </remarks>
        /// <param name="model">NoticeGroup</param>
        /// <returns>
        /// a single NoticeGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-notice-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveNoticeGroup([FromBody] NoticeGroupModel model)
        {
            model.CreadedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeGroupModel>()
            {
                Result = await noticeGroupService.SaveNoticeGroup(0, model)
            });
        }

        /// <summary>
        /// Update NoticeGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeGroup} 
        /// }
        /// </remarks>
        /// <param name="noticeGroupId">noticeGroupId</param>
        /// <param name="model">NoticeGroup</param>
        /// <returns>A newly created NoticeGroup</returns>
        /// <response code="201">Returns the updated NoticeGroup</response>
        /// <response code="400">If the NoticeGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-notice-group/{noticeGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateNoticeGroup(int noticeGroupId, [FromBody] NoticeGroupModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeGroupModel>()
            {
                Result = await noticeGroupService.SaveNoticeGroup(noticeGroupId, model)
            });
        }

        /// <summary>
        /// Delete a NoticeGroup
        /// </summary>
        /// <param name="noticeGroupId">noticeGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-notice-group/{noticeGroupId}")]
        public async Task<IHttpActionResult> DeleteNoticeGroup(int noticeGroupId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await noticeGroupService.DeleteNoticeGroup(noticeGroupId)
            });
        }

    }
}
