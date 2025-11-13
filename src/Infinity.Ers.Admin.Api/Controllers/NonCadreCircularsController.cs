using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// NonCadreCircular API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.NonCirculars)]
    [EnableCors("*", "*", "*")]
    public class NonCadreCircularsController : BaseController
    {
        private readonly IMinistryService ministryService;
        private readonly ICircularService _circularService;
        /// <summary>
        /// NonCadreCircularsController constructor with IMinistryService,ICircularService
        /// </summary>
        /// <param name="ministryService">Instance of IMinistryService</param>
        /// <param name="circularService">Instance of ICircularService</param>
        public NonCadreCircularsController(IMinistryService ministryService, ICircularService circularService)
        {
            this._circularService = circularService;
            this.ministryService = ministryService;
        }

        /// <summary>
        /// Get all non-cadre Circular
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{circular}],
        ///  total: total number of non-cadre Circular
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of non-cadre Circular object</returns>
        [HttpGet]
        [Route("get-non-cadre-circulars")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCirculars(int ps, int pn, string qs)
        {
            int total = 0;
            List<CircularModel> circulars = _circularService.Getcirculars((int)CircularType.NonCadre, ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<CircularModel>>()
            {
                Result = circulars,
                Total = total
            });
        }

        /// <summary>
        /// Get non-cadre Circular by Id 
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>Return a single instance of non-cadre Circular</returns>
        [HttpGet]
        [Route("get-non-cadre-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCircular(long circularId)
        {

            CircularViewModel vm = new CircularViewModel();
            vm.Circular = await _circularService.GetCircular(circularId);
            vm.Circular.RefId = _circularService.GetNewCircularRefId((int)CircularType.NonCadre);
            vm.Ministries = await ministryService.GetMinistrySelectModels((int)CircularType.NonCadre);
            return Ok(new ResponseMessage<CircularViewModel>
            {
                Result = vm
            });
        }

        /// <summary>
        /// Save non-cadre Circular
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circular} 
        /// }
        /// </remarks>
        /// <param name="model">Circular</param>
        /// <returns>
        /// a single of non-cadre Circular object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-non-cadre-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveCircular([FromBody] CircularModel model)
        {
            model.CreatedBy = base.UserId;
            model.CircularType = (int)CircularType.NonCadre;
            model.ProcessCode = XStatus.C.ToString();
            model.ReceiverId = model.CreatedBy.ToGuid();
            return Ok(new ResponseMessage<CircularModel>
            {
                Result = await _circularService.SaveCircular(0, model)
            });
        }

        /// <summary>
        /// Update non-cadre Circular
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {circular} 
        /// }
        /// </remarks>
        /// <param name="circularId">circularId</param>
        /// <param name="model">Circular</param>
        /// <returns>A newly created non-cadre Circular</returns>
        /// <response code="201">Returns the updated non-cadre Circular</response>
        /// <response code="400">If the non-cadre Circular is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-non-cadre-circular/{circularId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateCircular(long circularId, [FromBody] CircularModel model)
        {
            model.ModifiedBy = base.UserId;
            model.CircularType = (int)CircularType.NonCadre;
            return Ok(new ResponseMessage<CircularModel>
            {
                Result = await _circularService.SaveCircular(circularId, model)
            });
        }

        /// <summary>
        /// Delete a non-cadre Circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-none-cadre-circular")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteCircular(int circularId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await _circularService.DeleteCircular(circularId)
            });
        }

        /// <summary>
        /// Download non-cadre circular report of a particlar non-cadre circular
        /// </summary>
        /// <param name="circularId">circularId</param>
        /// <returns>
        /// Return pdf/xls formatted file
        /// </returns>
        [HttpGet]
        [Route("non-cadre-circular-report/{circularId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage CircularReport(long circularId)
        {
            if (circularId <= 0)
            {
                throw new InfinityArgumentMissingException("File not found");
            }
            var reportData = _circularService.GetCircularReport(circularId);

            // Create response using the report bytes.
            // Response headers are set to return a PDF document.
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "CircularReport.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }

    }
}
