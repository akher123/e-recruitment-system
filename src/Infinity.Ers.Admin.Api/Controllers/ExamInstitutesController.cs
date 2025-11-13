using Infinity.Ers.Api.Core;
using Infinity.Ers.Applicant.Api.Models;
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
{
    /// <summary>
    /// ExamInstitutes API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.ExamInstitutes)]
    [EnableCors("*", "*", "*")]
    public class ExamInstitutesController : BaseController
    {
        private readonly IExamInstituteService examInstituteService;
        private readonly IDivissionService divissionService;
        private readonly IDistrictService districtService;
        private readonly IUpazillaService upazillaService;
        /// <summary>
        /// ExamInstitutesController constructor with IExamInstituteService
        /// </summary>
        /// <param name="examInstituteService">Instance of IExamInstituteService</param>
        /// <param name="divissionService">Instance of IDivissionService</param>
        ///  <param name="districtService">Instance of IDistrictService</param>
        ///  <param name="upazillaService">Instance of IUpazillaService</param>
        public ExamInstitutesController(IExamInstituteService examInstituteService, IDivissionService divissionService, IDistrictService districtService, IUpazillaService upazillaService)
        {
            this.examInstituteService = examInstituteService;
            this.divissionService = divissionService;
            this.districtService = districtService;
            this.upazillaService = upazillaService;
        }

        /// <summary>
        /// Get all ExamInstitute
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{examInstitute}],
        ///  total: total number of ExamInstitute
        /// }
        /// </remarks>
        /// <param name="ps">Represents number of page size</param>
        /// <param name="pn">Represents number of page number</param>
        /// <param name="qs">Represents searching key</param>
        /// <returns>List of EmploymentType</returns>
        [HttpGet]
        [Route("get-exam-institutes")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetExamInstitutes(int ps, int pn, string qs)
        {
            int total = 0;
            List<ExamInstituteModel> models = examInstituteService.GetExamInstitutes(ps, pn, qs, out total);
            return Ok(new ResponseMessage<List<ExamInstituteModel>>()
            {
                Result = models,
                Total = total
            });
        }
        /// <summary>
        /// Get ExamInstitute by Id 
        /// </summary>
        /// <param name="examInstituteId"></param>
        /// <returns>a single ExamInstitute object</returns>
        [HttpGet]
        [Route("get-exam-institute")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamInstitute(long examInstituteId)
        {
            ExamInstituteViewModel vm = new ExamInstituteViewModel();
            vm.ExamInstitute = await examInstituteService.GetExamInstitute(examInstituteId);
            vm.Divisions = await divissionService.GetDivissionSelectModels();
            if (examInstituteId > 0)
            {
                vm.Districts = await districtService.GetDistrictSelectModelByDivission(vm.ExamInstitute.DivisionId);
                vm.Upazilas = await upazillaService.GetUpazilaSelectModelByDistrict(vm.ExamInstitute.DistrictId);
            }
            return Ok(new ResponseMessage<ExamInstituteViewModel>()
            {
                Result = vm
            });
        }
        /// <summary>
        /// Save ExamInstitute
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examInstitute} 
        /// }
        /// </remarks>
        /// <param name="model">ExamInstitute</param>
        /// <returns>
        /// a single ExamInstitute object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-exam-institute")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveExamInstitute([FromBody] ExamInstituteModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<ExamInstituteModel>()
            {
                Result = await examInstituteService.SaveExamInstitute(0, model)
            });
        }
        /// <summary>
        /// Update ExamInstitute
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {examInstitute} 
        /// }
        /// </remarks>
        /// <param name="examInstituteId">examInstituteId</param>
        /// <param name="model">EmploymentType</param>
        /// <returns>A newly created ExamInstitute</returns>
        /// <response code="201">Returns the updated ExamInstitute</response>
        /// <response code="400">If the ExamInstitute is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-exam-institute/{examInstituteId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateExamInstitute(int examInstituteId, [FromBody] ExamInstituteModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<ExamInstituteModel>()
            {
                Result = await examInstituteService.SaveExamInstitute(examInstituteId, model)
            });
        }
        /// <summary>
        /// Delete a ExamInstitute
        /// </summary>
        /// <param name="examInstituteId">examInstituteId</param>
        /// <returns>
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: true/false
        /// }
        /// </returns>
        [HttpDelete]
        [Route("delete-exam-institute/{examInstituteId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteExamInstitute(int examInstituteId)
        {
            return Ok(new ResponseMessage<bool>()
            {
                Result = await examInstituteService.DeleteExamInstitute(examInstituteId)
            });
        }
        /// <summary>
        /// Get District list  by DivisionId 
        /// </summary>
        /// <param name="divisionId"></param>
        /// <returns>a list of district that belong to a division</returns>

        [HttpGet]
        [Route("get-district-select-models/{divisionId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDistrictSelectModelByDivission(int divisionId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await districtService.GetDistrictSelectModelByDivission(divisionId)
            });
        }

        /// <summary>
        /// Get Upazila list  by DistrictId 
        /// </summary>
        /// <param name="districtId"></param>
        /// <returns>a list of upazila that belong to a district</returns>
        [HttpGet]
        [Route("get-upazila-select-models/{districtId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetUpazilaSelectModelByDistrict(int districtId)
        {
            return Ok(new ResponseMessage<List<CodeSelectModel>>
            {
                Result = await upazillaService.GetUpazilaSelectModelByDistrict(districtId)
            });
        }
    }
}
