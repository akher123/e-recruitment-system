
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;
using Infinity.Ers.Api.Core;
using Infinity.Ers.Configuration;

namespace Infinity.Ers.Admin.Api.Controllers
{/// <summary>
 ///UploadFilesCont API Controller
 /// </summary>
    [RoutePrefix(AdminRoutePrefix.UploadFile)]
    [EnableCors("*", "*", "*")]
    public class UploadFilesController : BaseController
    {
        [HttpPost]
        [Route("upload-file")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> PostFile()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }

            string root = ConfigurationResolver.Get().CircularUploadFolder;
            CustomMultipartFormDataStreamProvider provider = new CustomMultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);
            string fileName = System.IO.Path.GetFileName(provider.FileData[0].LocalFileName);
            //fileName=fileName.Replace(' ', '_');
            string imagePath = string.Format("{0}://{1}/{2}/{3}", Request.RequestUri.Scheme, Request.RequestUri.Authority, "Images", fileName);
            return Ok(new ResponseMessage<FileModel>
            {
                Result = new FileModel { FileName = fileName, FilePath = imagePath }
            });
        }

        [HttpPost]
        [Route("upload-result")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> PostResult()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }
            string root = ConfigurationResolver.Get().ResultUploadFolder;
            CustomMultipartFormDataStreamProvider provider = new CustomMultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);
            string fileName = System.IO.Path.GetFileName(provider.FileData[0].LocalFileName);
            return Ok(new ResponseMessage<FileModel>
            {
                Result = new FileModel { FileName = fileName }
            });
        }
    }
}
