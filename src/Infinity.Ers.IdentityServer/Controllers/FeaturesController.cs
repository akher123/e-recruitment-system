using Infinity.Ers.Api.Core;
using Infinity.Ers.Configuration;
using Infinity.Ers.Configuration.Models;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.IdentityServer.Controllers
{
    [RoutePrefix(IdentityRoutePrefix.Feature)]
    [EnableCors("*", "*", "*")]
    public class FeaturesController : BaseController
    {
        private readonly IFeatureService featureService;
        private readonly IModuleService moduleService;
        public FeaturesController(IFeatureService featureService, IModuleService moduleService)
        {
            this.featureService = featureService;
            this.moduleService = moduleService;
        }
        [HttpGet]
        [Route("get-features")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFeaturs(int pageSize, int pageNumber, string searchString)
        {
            int total = 0;
            List<Infinity.Ers.Configuration.ServiceModel.FeatureModel> modules = featureService.GetFeatures(pageSize, pageNumber, searchString, "", out total);
            return Ok(new ResponseMessage<List<Infinity.Ers.Configuration.ServiceModel.FeatureModel>>()
            {
                Result = modules,
                Total = total
            });
        }

        [HttpGet]
        [Route("get-feature")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetFeature(int featureId)
        {
            Infinity.Ers.Configuration.ServiceModel.FeatureModel model = featureService.GetFeature(featureId);
            List<SelectModel> modules = moduleService.GetModules();
            return Ok(new ResponseMessage<Models.FeatureViewModel>
            {
                Result = new Models.FeatureViewModel
                {
                    Modules = modules,
                    Feature=model
                }
            });
        }
        [HttpPost]
        [ModelValidation]
        [Route("save-feature")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult SaveFeature([FromBody] Infinity.Ers.Configuration.ServiceModel.FeatureModel model)
        {
            return Ok(new ResponseMessage<Infinity.Ers.Configuration.ServiceModel.FeatureModel>
            {
                Result = featureService.Save(0, model)
            });
        }

        [HttpPut]
        [Route("update-feature/{featureId}")]
        [ModelValidation]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult UpdateFeature(int featureId, [FromBody] Infinity.Ers.Configuration.ServiceModel.FeatureModel model)
        {
            return Ok(new ResponseMessage<Infinity.Ers.Configuration.ServiceModel.FeatureModel>
            {
                Result = featureService.Save(featureId, model)
            });
        }

        [HttpDelete]
        [Route("delete-feature/{featureId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult DeleteFeatue(int featureId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = featureService.Delete(featureId) > 0
            });
        }
        [HttpGet]
        [Route("download-feature")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin + "," + Roles.User)]
        public HttpResponseMessage downloadModuleReport()
        {
            var reportData = featureService.downloadFeatureReport();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "Feature.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }
    }
}
