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
    /// ExamTypes API Controller
    ///</summary>
    [RoutePrefix(AdminRoutePrefix.ExamTypes)]
    [EnableCors("*", "*", "*")]
    public class ExamTypesController:BaseController
    {
        private readonly IExamTypeService examTypeService;
        /// <summary>
        /// ExamTypesController constructor with IExamTypeService
        /// </summary>
        /// <param name="examTypeService">Instance of IExamTypeService</param>
        public ExamTypesController(IExamTypeService examTypeService)
        {
            this.examTypeService = examTypeService;
        }
        /// <summary>
        /// Get all ExamType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{examType}],
        ///  total: total number of examType
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get-exam-types")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetExamTypes(int ps, int pn, string qs)
        {
            int total = 0;
            List<ExamTypeModel> examTypes = examTypeService.GetExamTypes(ps, pn,qs, out total);
            return Ok(new ResponseMessage<List<ExamTypeModel>>()
            {
                Result = examTypes,
                Total = total
            });
        }
        /// <summary>
        /// Get Blood ExamType by Id 
        /// </summary>
        /// <param name="examTypeId"></param>
        /// <returns>Return a single instance of ExamType</returns>
        [HttpGet]
        [Route("get-exam-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamType(int examTypeId)
        {
            ExamTypeModel model = await examTypeService.GetExamType(examTypeId);
            return Ok(new ResponseMessage<ExamTypeModel>
            {
                Result = model
            });
        }

        /// <summary>
        /// Save ExamType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examType} 
        /// }
        /// </remarks>
        /// <param name="model">ExamType</param>
        /// <returns>
        /// a single ExamType object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-exam-type")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExamType([FromBody] ExamTypeModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExamTypeModel>
            {
                Result = await examTypeService.SaveExamType(0, model)
            });
        }

        /// <summary>
        /// Update ExamType
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examType} 
        /// }
        /// </remarks>
        /// <param name="examTypeId">examTypeId</param>
        /// <param name="model">ExamType</param>
        /// <returns>A newly created ExamType</returns>
        /// <response code="201">Returns the updated ExamType</response>
        /// <response code="400">If the ExamType is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-exam-type/{examTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExamType(int examTypeId, [FromBody] ExamTypeModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExamTypeModel>
            {
                Result = await examTypeService.SaveExamType(examTypeId, model)

            });
        }
        /// <summary>
        /// Delete a ExamType
        /// </summary>
        /// <param name="examTypeId">examTypeId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        [HttpDelete]
        [Route("delete-exam-type/{examTypeId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteExamType(int examTypeId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await examTypeService.DeleteExamType(examTypeId)
            });
        }

    }
}
