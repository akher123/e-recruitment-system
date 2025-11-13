using Infinity.Ers.Admin.Api.Models;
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
    /// Grade API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.Grades)]
    [EnableCors("*", "*", "*")]
    public class GradesController : BaseController
    {
        private readonly IGradeService _gradeService;
        /// <summary>
        /// GradesController constructor with IGradeService
        /// </summary>
        /// <param name="gradeService">Instance of IGradeService</param>
        public GradesController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        /// <summary>
        /// Get all Grade
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{grade}],
        ///  total: total number of Grade
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>Return list of Grade object</returns>
        [HttpGet]
        [Route("get-grades")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetGrades(int ps, int pn,string qs)
        {
            int total = 0;
            List<GradeModel> models = _gradeService.GetGrades(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<GradeModel>>()
            {
                Result = models,
                Total = total
            });
        }

        /// <summary>
        /// Get Grade by Id 
        /// </summary>
        /// <param name="gradeId">gradeId</param>
        /// <returns>Return a single instance of Grade</returns>
        [HttpGet]
        [Route("get-grade")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetGrade(int gradeId)
        {
            GradeModel model = await _gradeService.GetGrade(gradeId);
            return Ok(new ResponseMessage<GradeModel>()
            {
                Result = model
            });
        }

        /// <summary>
        /// Save Grade
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {grade} 
        /// }
        /// </remarks>
        /// <param name="model">Grade</param>
        /// <returns>
        /// a single of Grade object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-grade")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveGrade([FromBody] GradeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<GradeModel>()
            {
                Result = await _gradeService.SaveGrade(0, model)
            });
        }

        /// <summary>
        /// Update Grade
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {grade} 
        /// }
        /// </remarks>
        /// <param name="gradeId">gradeId</param>
        /// <param name="model">Grade</param>
        /// <returns>A newly created Grade</returns>
        /// <response code="201">Returns the updated Grade</response>
        /// <response code="400">If the Grade is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-grade/{gradeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateGrade(int gradeId, [FromBody] GradeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<GradeModel>()
            {
                Result = await _gradeService.SaveGrade(gradeId, model)
            });
        }

        /// <summary>
        /// Delete a Grade
        /// </summary>
        /// <param name="gradeId">gradeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-grade/{gradeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteGrade(int gradeId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await _gradeService.DeleteGrade(gradeId)
            });
        }
    }
}
