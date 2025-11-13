(function () {
    'use strict';
    angular.module('app').service('seatPlanDetailService', ['dataConstants', 'apiHttpService', seatPlanDetailService]);

    function seatPlanDetailService(dataConstants, apiHttpService) {
        var service = {
            getSeatPlanDetails: getSeatPlanDetails,
            getSeatPlanDetail: getSeatPlanDetail,
            saveSeatPlanDetail: saveSeatPlanDetail,
            updateSeatPlanDetail: updateSeatPlanDetail,
            deleteSeatPlanDetail: deleteSeatPlanDetail,
            getDistrictsByDivision: getDistrictsByDivision,
            getUpazilaByDistrict: getUpazilaByDistrict,
            getExamInstitutionByUpazila: getExamInstitutionByUpazila,
            downloadCenterDetail: downloadCenterDetail

        };
        return service;

        function getSeatPlanDetails(basicSeatPlanId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'get-seat-plan-details?basicSeatPlanId=' + basicSeatPlanId;
            return apiHttpService.GET(url);
        }

        function getSeatPlanDetail(seatPlanDetailId,basicSeatPlanId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'get-seat-plan-detail?seatPlanDetailId=' + seatPlanDetailId + '&basicSeatPlanId=' + basicSeatPlanId;
            return apiHttpService.GET(url);
        }
        function saveSeatPlanDetail(data) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'save-seat-plan-detail';
            return apiHttpService.POST(url, data);
        }


        function updateSeatPlanDetail(seatPlanDetailId, data) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'update-seat-plan-detail/' + seatPlanDetailId;
            return apiHttpService.PUT(url, data);
        }

		function deleteSeatPlanDetail(seatPlanDetailId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'delete-seat-plan-detail/' + seatPlanDetailId;
            return apiHttpService.DELETE(url);
        }
        function getDistrictsByDivision(divisionId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'get-district-select-models/' + divisionId;
            return apiHttpService.GET(url);
        }

        function getUpazilaByDistrict(districtId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'get-upazila-select-models/' + districtId;
            return apiHttpService.GET(url);
        }

        function getExamInstitutionByUpazila(upazilaId) {
            var url = dataConstants.SEAT_PLAN_DETAIL_URL + 'get-exam-institution-select-models/' + upazilaId;
            return apiHttpService.GET(url);
        }
        function downloadCenterDetail(seatPlandetailId) {
            return dataConstants.SEAT_PLAN_DETAIL_URL + 'download-center-detail?seatPlandetailId=' + seatPlandetailId;
        }
    }
})();