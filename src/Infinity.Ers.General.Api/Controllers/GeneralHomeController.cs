
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.ExceptionHelper;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.General.Api.Controllers
{
    [RoutePrefix(GeneralRoutePrefix.PublicHomePage)]
    [EnableCors("*", "*", "*")]
    public  class GeneralHomeController:ApiController
    {
        private readonly INoticeGroupService noticeGroupService;
        public GeneralHomeController(INoticeGroupService noticeGroupService)
        {
            this.noticeGroupService = noticeGroupService;
        }

        [HttpGet]
        [Route("get-notice-groups")]
        [AllowAnonymous]
        public  IHttpActionResult GetPublicNotice()
        {
            List<NoticeGroupModel> noticeGroups =  noticeGroupService.GetNoticeGroups();
            return Ok(new ResponseMessage<List<NoticeGroupModel>>()
            {
                Result = noticeGroups
            });
        }

        [HttpGet]
        [Route("get-notice-details")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> GetNoticeDetails(int noticeSubGroupId)
        {
            List<NoticeDetailModel> noticeDetailModels = await noticeGroupService.GetNoticeDetails(noticeSubGroupId);
            return Ok(new ResponseMessage<List<NoticeDetailModel>>()
            {
                Result = noticeDetailModels
            });
        }

        [HttpGet]
        [Route("download-notice-file/{fileName}")]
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
