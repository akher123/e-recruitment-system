using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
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
    /// NoticeSubGroup API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.NoticeSubGroups)]
    [EnableCors("*", "*", "*")]
    public class NoticeSubGroupsController : BaseController
    {
        private readonly INoticeSubGroupService noticeSubGroupService;
        private readonly INoticeGroupService noticeGroupService;
        /// <summary>
        /// NoticeSubGroupsController constructor with INoticeSubGroupService
        /// </summary>
        /// <param name="noticeSubGroupService">Instance of INoticeSubGroupService</param>
        /// <param name="noticeGroupService">Instance of INoticeGroupService</param>
        public NoticeSubGroupsController(INoticeSubGroupService noticeSubGroupService, INoticeGroupService noticeGroupService)
        {
            this.noticeSubGroupService = noticeSubGroupService;
            this.noticeGroupService = noticeGroupService;
        }

        /// <summary>
        /// Get all NoticeSubGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{noticeSubGroup}],
        ///  total: total number of NoticeSubGroup
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of NoticeSubGroup object</returns>
        [HttpGet]
        [Route("get-notice-sub-groups")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetNoticeSubGroups(int ps, int pn, string qs)
        {
            int total = 0;
            List<NoticeSubGroupModel> models = noticeSubGroupService.GetNoticeSubGroups(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<NoticeSubGroupModel>>()
            {
                Result = models,
                Total = total
            });

        }

        /// <summary>
        /// Get NoticeSubGroup by Id 
        /// </summary>
        /// <param name="noticeSubGroupId">noticeSubGroupId</param>
        /// <returns>Return a single instance of NoticeSubGroup</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-notice-sub-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetNoticeSubGroup(int noticeSubGroupId)
        {
            NoticeSubGroupViewModel vm = new NoticeSubGroupViewModel();
            vm.NoticeSubGroup = await noticeSubGroupService.GetNoticeSubGroup(noticeSubGroupId);
            vm.NoticeGroups = await noticeGroupService.GetNoticeGroupSelectModel();
            return Ok(new ResponseMessage<NoticeSubGroupViewModel>()
            {
                Result = vm

            });
        }

        /// <summary>
        /// Save NoticeSubGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeSubGroup} 
        /// }
        /// </remarks>
        /// <param name="model">NoticeSubGroup</param>
        /// <returns>
        /// a single NoticeSubGroup object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-notice-sub-group")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveNoticeSubGroup([FromBody]NoticeSubGroupModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeSubGroupModel>()
            {
                Result = await noticeSubGroupService.SaveNoticeSubGroup(0, model)
            });
        }

        /// <summary>
        /// Update NoticeSubGroup
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeSubGroup} 
        /// }
        /// </remarks>
        /// <param name="noticeSubGroupId">noticeSubGroupId</param>
        /// <param name="model">NoticeSubGroup</param>
        /// <returns>A newly created NoticeSubGroup</returns>
        /// <response code="201">Returns the updated NoticeSubGroup</response>
        /// <response code="400">If the NoticeSubGroup is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-notice-sub-group/{noticeSubGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateNoticeSubGroup(int noticeSubGroupId, [FromBody]NoticeSubGroupModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeSubGroupModel>()
            {
                Result = await noticeSubGroupService.SaveNoticeSubGroup(noticeSubGroupId, model)
            });
        }

        /// <summary>
        /// Delete a NoticeSubGroup
        /// </summary>
        /// <param name="noticeSubGroupId">noticeSubGroupId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-notice-sub-group/{noticeSubGroupId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteNoticeSubGroup(int noticeSubGroupId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await noticeSubGroupService.DeleteNoticeSubGroup(noticeSubGroupId)
            });
        }
    }
}
