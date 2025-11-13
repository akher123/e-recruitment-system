using Infinity.Ers.Admin.Api.Models;
using Infinity.Ers.Api.Core;
using Infinity.Ers.ApplicationService;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Infinity.Ers.Admin.Api.Controllers
{
    /// <summary>
    /// SeatPlanDetail API Controller
    /// </summary>
    [RoutePrefix(AdminRoutePrefix.SeatPlanDetails)]
    [EnableCors("*", "*", "*")]
    public class SeatPlanDetailsController : BaseController
    {
        private readonly IBasicSeatPlanService basicSeatPlanService;
        private readonly ISeatPlanDetailService seatPlanDetailService;
        private readonly ICircularExamCenterService _circularExamCenterService;
        private readonly IDistrictService districtService;
        private readonly IUpazillaService upazillaService;
        private readonly IExamInstituteService examInstituteService;
        /// <summary>
        /// GendersController constructor with IGenderService
        /// </summary>
        /// <param name="seatPlanDetailService">Instance of ISeatPlanDetailService</param>
        /// <param name="divissionService">Instance of IDivissionService</param>
        /// <param name="districtService">Instance of IDistrictService</param>
        /// <param name="upazillaService">Instance of IUpazillaService</param>
        /// <param name="examInstituteService">Instance of IExamInstituteService</param>
        /// <param name="basicSeatPlanService">Instance of ISeatPlanDetailService</param>
        public SeatPlanDetailsController(ISeatPlanDetailService seatPlanDetailService,
             ICircularExamCenterService circularExamCenterService,
             IDistrictService districtService,
             IUpazillaService upazillaService,
             IExamInstituteService examInstituteService,
             IBasicSeatPlanService basicSeatPlanService
            )
        {
            this.seatPlanDetailService = seatPlanDetailService;
            this._circularExamCenterService = circularExamCenterService;
            this.districtService = districtService;
            this.upazillaService = upazillaService;
            this.examInstituteService = examInstituteService;
            this.basicSeatPlanService = basicSeatPlanService;
        }

        /// <summary>
        /// Get all SeatPlanDetail by BasicSeatPlanId
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: [{seatPlanDetail}],
        ///  total: total number of SeatPlanDetail
        /// }
        /// </remarks>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <returns>Return list of SeatPlanDetail object</returns>
        [HttpGet]
        [Route("get-seat-plan-details")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public IHttpActionResult GetSeatPlanDetails(int basicSeatPlanId)
        {
            List<SeatPlanDetailModel> models = seatPlanDetailService.GetSeatPlanDetails(basicSeatPlanId);
            return Ok(new ResponseMessage<List<SeatPlanDetailModel>>()
            {
                Result = models
            });
        }

        /// <summary>
        /// Get SeatPlanDetail by Id and BasicSeatPlanId
        /// </summary>
        /// <param name="seatPlanDetailId">seatPlanDetailId</param>
        /// <param name="basicSeatPlanId">basicSeatPlanId</param>
        /// <returns>Return a single instance of SeatPlanDetail</returns>
        [HttpGet]
        [Route("get-seat-plan-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetSeatPlanDetail(int seatPlanDetailId, int basicSeatPlanId)
        {
            SeatPlanDetailViewModel vm = new SeatPlanDetailViewModel();
            vm.BasicSeatPlan = await basicSeatPlanService.GetBasicSeatPlan(basicSeatPlanId);
            vm.SeatPlanDetail = await seatPlanDetailService.GetSeatPlanDetail(seatPlanDetailId);
            if(vm.SeatPlanDetail != null)
            {
                vm.SeatPlanDetail.BasicSeatPlanId = basicSeatPlanId;

            }
            if (vm.BasicSeatPlan != null)
            {
                if (vm.BasicSeatPlan.CircularDetailId != null)
                {
                    vm.Divisions = await _circularExamCenterService.GetExaminationCentersSelectModelByCircularDetailId(vm.BasicSeatPlan.CircularDetailId??0);

                }
                else
                {
                    vm.Divisions = await _circularExamCenterService.GetExaminationCentersSelectModelByCircularId(vm.BasicSeatPlan.CircularId);

                }

            }
            if (vm.SeatPlanDetail.SeatPlanDetailId > 0)
            {
                vm.Districts = await districtService.GetDistrictSelectModelByDivission(vm.SeatPlanDetail.DivisionId);
                vm.Upazilas = await upazillaService.GetUpazilaSelectModelByDistrict(vm.SeatPlanDetail.DistrictId);
                vm.ExamInstitutes = await examInstituteService.GetExamInstitutionSelectModelByUpazila(vm.SeatPlanDetail.UpazilaId);
            }
            return Ok(new ResponseMessage<SeatPlanDetailViewModel>
            {
                Result = vm
            });
        }


        /// <summary>
        /// Save SeatPlanDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {seatPlanDetail} 
        /// }
        /// </remarks>
        /// <param name="model">SeatPlanDetail</param>
        /// <returns>
        /// a single of SeatPlanDetail object
        /// </returns>
        [HttpPost]
        [ModelValidation]
        [Route("save-seat-plan-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> SaveSeatPlanDetail([FromBody] SeatPlanDetailModel model)
        {
            model.CreatedBy = base.UserId;
            return Ok(new ResponseMessage<SeatPlanDetailModel>
            {
                Result = await seatPlanDetailService.SaveSeatPlanDetail(0, model)
            });
        }


        /// <summary>
        /// Update SeatPlanDetail
        /// </summary>
        /// <remarks>
        /// response data:
        /// {
        ///  isError:true/false,
        ///  message:"error message",
        ///  result: {seatPlanDetail} 
        /// }
        /// </remarks>
        /// <param name="seatPlanDetailId">seatPlanDetailId</param>
        /// <param name="model">SeatPlanDetail</param>
        /// <returns>A newly created SeatPlanDetail</returns>
        /// <response code="201">Returns the updated SeatPlanDetail</response>
        /// <response code="400">If the SeatPlanDetail is null</response> 
        [HttpPut]
        [ModelValidation]
        [Route("update-seat-plan-detail/{seatPlanDetailId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> UpdateSeatPlanDetail(int seatPlanDetailId, [FromBody]SeatPlanDetailModel model)
        {
            model.ModifiedBy = base.UserId;
            return Ok(new ResponseMessage<SeatPlanDetailModel>()
            {
                Result = await seatPlanDetailService.SaveSeatPlanDetail(seatPlanDetailId, model)
            });
        }
        [HttpDelete]
        [Route("delete-seat-plan-detail/{seatPlanDetailId}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> DeleteSeatPlanDetail(int seatPlanDetailId)
        {
            return Ok(new ResponseMessage<bool>
            {
                Result = await seatPlanDetailService.DeleteSeatPlanDetail(seatPlanDetailId)
            });
        }

        [HttpGet]
        [Route("get-district-select-models/{divisionId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetDistrictSelectModelByDivision(int divisionId)
        {
            return Ok(new ResponseMessage<List<SelectModel>>
            {
                Result = await districtService.GetDistrictSelectModelByDivission(divisionId)
            });
        }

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

        [HttpGet]
        [Route("get-exam-institution-select-models/{upazillaId:int}")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public async Task<IHttpActionResult> GetExamInstitutionSelectModelByUpazila(int upazillaId)
        {
            return Ok(new ResponseMessage<List<CodeSelectModel>>
            {
                Result = await examInstituteService.GetExamInstitutionSelectModelByUpazila(upazillaId)
            });
        }

        [HttpGet]
        [Route("download-center-detail")]
        [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Admin)]
        public HttpResponseMessage DownloadCenterDetail(int seatPlandetailId)
        {
            var reportData = seatPlanDetailService.DownloadCenterDetail(seatPlandetailId);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(reportData) };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = "CenterDetail.pdf" };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }


    }



}
