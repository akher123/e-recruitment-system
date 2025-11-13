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
{/// <summary>
 /// Country API Controller
 /// </summary>
    [RoutePrefix(AdminRoutePrefix.Countrys)]
    [EnableCors("*", "*", "*")]
    public class CountrysController : BaseController
    {
        private readonly ICountryService countryService;
        private readonly IMinistryService ministryService;
        /// <summary>
        /// CountrysController constructor with ICountryService
        /// </summary>
        /// <param name="ministryService">Instance of IMinistryService</param>
        /// <param name="countryService">Instance of ICountryService</param>
        public CountrysController(IMinistryService ministryService, ICountryService countryService)
        {
            this.countryService = countryService;
            this.ministryService = ministryService;
        }

        /// <summary>
        /// Get all Country
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{country}],
        ///  total: total number of country
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Country object</returns>
        [HttpGet]
        [Route("get-countrys")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetCountrys(int ps, int pn, string qs)
        {
            int total = 0;
            List<CountryModel> countrys = countryService.GetCountrys(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<CountryModel>>()
            {
                Result = countrys,
                Total = total
            });
        }
        /// <summary>
        /// Get Country by Id 
        /// </summary>
        /// <param name="countryId">countryId</param>
        /// <returns>Return a single instance of Country</returns>
        [HttpGet]
        [Route("get-country")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetCountry(int countryId)
        {
            CountryModel model = await countryService.GetCountry(countryId);
            return Ok(new ResponseMessage<CountryModel>
            {
                Result = model
            });
        }
        /// <summary>
        /// Save Country
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {country} 
        /// }
        /// </remarks>
        /// <param name="model">Country</param>
        /// <returns>
        /// a single Country object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-country")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveCountry([FromBody] CountryModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<CountryModel>
            {
                Result = await countryService.SaveCountry(0, model)
            });
        }
        /// <summary>
        /// Update Country
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {country} 
        /// }
        /// </remarks>
        /// <param name="countryId">countryId</param>
        /// <param name="model">Country</param>
        /// <returns>A newly created Country</returns>
        /// <response code="201">Returns the updated Country</response>
        /// <response code="400">If the Country is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-country/{countryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateCountry(int countryId, [FromBody] CountryModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<CountryModel>
            {
                Result = await countryService.SaveCountry(countryId, model)

            });
        }
        /// <summary>
        /// Delete a Country
        /// </summary>
        /// <param name="countryId">countryId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-country/{countryId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteCountry(int countryId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await countryService.DeleteCountry(countryId)
            });
        }
    }
}
