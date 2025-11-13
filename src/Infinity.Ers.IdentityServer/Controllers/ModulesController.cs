using Infinity.Ers.Api.Core;
using Infinity.Ers.Configuration;
using Infinity.Ers.Configuration.ServiceModel;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [RoutePrefix(IdentityRoutePrefix.Module)]
    [EnableCors("*", "*", "*")]
    public class ModulesController : BaseController
    {
        private readonly IModuleService moduleService;
        public ModulesController(IModuleService moduleService)
        {
            this.moduleService = moduleService;
        }
        [HttpGet]
        [Route("get-modules")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetModules(int pageSize, int pageNumber, string searchString)
        {

            int total = 0;
            List<ModuleModel> modules = moduleService.GetModules(pageSize, pageNumber, searchString, out total);
            return Ok(new ResponseMessage<List<ModuleModel>>()
            {
                Result = modules,
                Total = total
            });
        }

        [HttpGet]
        [Route("get-module")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetModule(int moduleId)
        {
            ModuleModel model = moduleService.GetModule(moduleId);
            return Ok(new ResponseMessage<ModuleModel>
            {
                Result = model
            });
        }
        [HttpPost]
        [ModelValidation]
        [Route("save-module")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult SaveModule([FromBody] ModuleModel model)
        {
            return Ok(new ResponseMessage<ModuleModel>
            {
                Result = moduleService.Save(0, model)
            });
        }

        [HttpPut]
        [ModelValidation]
        [Route("update-module/{moduleId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult UpdateModule(int moduleId, [FromBody] ModuleModel model)
        {
            return Ok(new ResponseMessage<ModuleModel>
            {
                Result = moduleService.Save(moduleId, model)
            });
        }

        [HttpDelete]
        [Route("delete-module/{moduleId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult DeleteModule(int moduleId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = moduleService.Delete(moduleId) > 0
            });
        }

        [HttpGet]
        [Route("get-module-features")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin + "," + Roles.User)]
        public IHttpActionResult GetModuleFeatures()
        {
            return Ok(new ResponseMessage<List<ModuleModel>>
            {
                Result = moduleService.GetModuleFeatures()
            });
        }

        [HttpGet]
        [Route("download-module")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin + "," + Roles.User)]
        public HttpResponseMessage downloadModuleReport()
        {
            var reportData = moduleService.downloadModuleReport();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "Module.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }

    }
}
