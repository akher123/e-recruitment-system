using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// Gender API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Genders)]
    [EnableCors("*", "*", "*")]
    public class GendersController : BaseController
    {
        private readonly IGenderService _genderService;
        /// <summary>
        /// GendersController constructor with IGenderService
        /// </summary>
        /// <param name="genderService">Instance of IGenderService</param>
        public GendersController(IGenderService genderService)
        {
            _genderService = genderService;
        }

        /// <summary>
        /// Get all Gender
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{gender}],
        ///  total: total number of Gender
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Gender object</returns>
        [HttpGet]
        [Route("get-genders")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetGenders(int ps, int pn,string qs)
        {
            int total = 0;
            List<GenderModel> models = _genderService.GetGenders(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<GenderModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Gender by Id 
        /// </summary>
        /// <param name="genderId">genderId</param>
        /// <returns>Return a single instance of Gender</returns>
        [HttpGet]
        [Route("get-gender")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetGender(int genderId)
        {
            GenderModel model = await _genderService.GetGender(genderId);
            return Ok(new ResponseMessage<GenderModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Gender
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {gender} 
        /// }
        /// </remarks>
        /// <param name="model">Gender</param>
        /// <returns>
        /// a single of Gender object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-gender")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveGender([FromBody] GenderModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<GenderModel>()
            {
                Result = await _genderService.SaveGender(0, model)
            });
        }

        /// <summary>
        /// Update Gender
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {gender} 
        /// }
        /// </remarks>
        /// <param name="genderId">genderId</param>
        /// <param name="model">Gender</param>
        /// <returns>A newly created Gender</returns>
        /// <response code="201">Returns the updated Gender</response>
        /// <response code="400">If the Gender is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-gender/{genderId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateGender(int genderId, [FromBody] GenderModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<GenderModel>()
            {
                Result = await _genderService.SaveGender(genderId, model)
            });
        }

        /// <summary>
        /// Delete a Gender
        /// </summary>
        /// <param name="genderId">genderId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-gender/{genderId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteGender(int genderId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _genderService.DeleteGender(genderId)
            });
        }
    }
}
