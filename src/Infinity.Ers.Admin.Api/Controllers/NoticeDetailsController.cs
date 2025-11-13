using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// NoticeDetail API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.NoticeDetails)]
    [EnableCors("*", "*", "*")]
    public class NoticeDetailsController : BaseController
    {
        private readonly INoticeDetailService noticeDetailService;
        private readonly INoticeSubGroupService noticeSubGroupService;
        /// <summary>
        /// NoticeDetailsController constructor with INoticeDetailService,INoticeSubGroupService
        /// </summary>
        /// <param name="noticeSubGroupService">Instance of INoticeSubGroupService</param>
        /// <param name="noticeDetailService">Instance of INoticeDetailService</param>
        public NoticeDetailsController(INoticeSubGroupService noticeSubGroupService,INoticeDetailService  noticeDetailService)
        {
            this.noticeDetailService = noticeDetailService;
            this.noticeSubGroupService = noticeSubGroupService;
        }

        /// <summary>
        /// Get all NoticeDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{noticeDetail}],
        ///  total: total number of NoticeDetail
        /// }
        /// </remarks>
        /// <returns>Return list of NoticeDetail object</returns>
        [HttpGet]
        [Route("get-notice-details")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetNoticeDetails(int noticeSubGroupId)
        {
            NoticeViewModel vm = new NoticeViewModel();
            vm.NoticeDetails = await noticeDetailService.GetNoticeDetails(noticeSubGroupId);
            vm.NoticeSubGroup = await noticeSubGroupService.GetNoticeSubGroup(noticeSubGroupId);
            return Ok(new ResponseMessage<NoticeViewModel>()
            {
                Result = vm
            });
        }

        /// <summary>
        /// Get all NoticeDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{noticeDetail}],
        ///  total: total number of NoticeDetail
        /// }
        /// </remarks>
        /// <param name="noticeId">Represents a unique notice</param>
        /// <param name="noticeSubGroupId">Represents a unique noticeSubGroup </param>
        /// <param name="noticeGroupId">Represents  a unique noticeGroup</param>
        /// <returns>Return list of NoticeDetail object</returns>
        [HttpGet]
        [ModelValidation]
        [Route("get-notice-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetNoticeDetail(int noticeId, int noticeSubGroupId, int noticeGroupId)
        {
            NoticeViewModel vm = new NoticeViewModel();
            vm.NoticeDetail = await noticeDetailService.GetNoticeDetail(noticeId);
            vm.NoticeSubGroup = await noticeSubGroupService.GetNoticeSubGroup(noticeSubGroupId);
            vm.NoticeDetail.NoticeSubGroupId = noticeSubGroupId;
            return Ok(new ResponseMessage<NoticeViewModel>()
            {
                Result = vm

            });
        }

        /// <summary>
        /// Save NoticeDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeDetail} 
        /// }
        /// </remarks>
        /// <param name="model">NoticeDetail</param>
        /// <returns>
        /// a single NoticeDetail object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-notice-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveNoticeDetail([FromBody]NoticeDetailModel model)
        {
            model.CreadedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeDetailModel>()
            {
                Result = await noticeDetailService.SaveNoticeDetail(0, model)
            });
        }


        /// <summary>
        /// Update NoticeDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {noticeDetail} 
        /// }
        /// </remarks>
        /// <param name="noticeId">noticeId</param>
        /// <param name="model">NoticeDetail</param>
        /// <returns>A newly created NoticeDetail</returns>
        /// <response code="201">Returns the updated NoticeDetail</response>
        /// <response code="400">If the NoticeDetail is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-notice-detail/{noticeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateBoard(int noticeId, [FromBody]NoticeDetailModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<NoticeDetailModel>()
            {
                Result = await noticeDetailService.SaveNoticeDetail(noticeId, model)
            });
        }

        /// <summary>
        /// Delete a NoticeDetail
        /// </summary>
        /// <param name="noticeId">noticeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-notice-detail/{noticeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteNoticeDetail(int noticeId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await noticeDetailService.DeleteNoticeDetail(noticeId)
            });
        }


        /// <summary>
        /// Download NoticeDetail
        /// </summary>
        /// <param name="fileName">fileName</param>
        /// <returns>
        /// Domnload NoticeDetail from server by name
        /// </returns>
        [HttpGet]
        [Route("download-file/{fileName}")]
        public HttpResponseMessage DownloadFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new InfinityArgumentMissingException("File not exists!");
            }
            string root = ConfigurationResolver.Get().CircularUploadFolder;
            string filePath = Path.Combine(root, fileName);
            if (!File.Exists(filePath))
            {
                throw new InfinityArgumentMissingException("File not exists!");
            }

            using (MemoryStream ms = new MemoryStream())
            {
                using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] bytes = new byte[file.Length];
                    file.Read(bytes, 0, (int)file.Length);
                    ms.Write(bytes, 0, (int)file.Length);

                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                    httpResponseMessage.Content = new ByteArrayContent(bytes.ToArray());
                    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    httpResponseMessage.Content.Headers.ContentDisposition.FileName = fileName;
                    httpResponseMessage.StatusCode = HttpStatusCode.OK;
                    return httpResponseMessage;
                }
            }

        }

    }
}
