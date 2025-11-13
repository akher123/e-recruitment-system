(function () {
    'use strict';
    angular.module('app').service('basicSeatPlanService', ['dataConstants', 'apiHttpService', basicSeatPlanService]);

    function basicSeatPlanService(dataConstants, apiHttpService) {
        var service = {
            getBasicSeatPlans: getBasicSeatPlans,
            getBasicSeatPlan: getBasicSeatPlan,
            deleteBasicSeatPlan: deleteBasicSeatPlan,
            GetCircularDetailByCircular: GetCircularDetailByCircular,
            saveBasicSeatPlan: saveBasicSeatPlan,
            getSeatPlanDetails: getSeatPlanDetails,
            downloadSeatPlanDetails: downloadSeatPlanDetails,
            updateBasicSeatPlan: updateBasicSeatPlan
        };
        return service;

        function getBasicSeatPlans() {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-basic-seat-plans';
            return apiHttpService.GET(url);
        }

        function deleteBasicSeatPlan(basicSeatPlanId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'delete-basic-seat-plan/' + basicSeatPlanId;
            return apiHttpService.DELETE(url);
        }

        function getBasicSeatPlan(basicSeatPlanId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-basic-seat-plan?basicSeatPlanId=' + basicSeatPlanId;
            return apiHttpService.GET(url);
        }
        function GetCircularDetailByCircular(circularId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-circular-detail-select-models/' + circularId;
            return apiHttpService.GET(url);
        }

        function saveBasicSeatPlan(data) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'save-basic-seat-plan';
            return apiHttpService.POST(url, data);
        }

        function updateBasicSeatPlan(basicSeatPlanId,data) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'update-basic-seat-plan/' + basicSeatPlanId;
            return apiHttpService.PUT(url, data);
        }

        

        function getSeatPlanDetails(basicSeatPlanId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-seat-plan-details/' + basicSeatPlanId;
            return apiHttpService.GET(url);
        }

        function getDistrictsByDivision(divisionId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-district-select-models/' + divisionId;
            return apiHttpService.GET(url);
        }

        function getUpazilaByDistrict(districtId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-upazila-select-models/' + districtId;
            return apiHttpService.GET(url);
        }

        function getExamInstitutionByUpazila(upazilaId) {
            var url = dataConstants.BASIC_SEAT_PLAN_URL + 'get-exam-institution-select-models/' + upazilaId;
            return apiHttpService.GET(url);
        }

        function downloadSeatPlanDetails(basicSeatPlanId) {
            return dataConstants.BASIC_SEAT_PLAN_URL + 'download-seat-plan?basicSeatPlanId=' + basicSeatPlanId;
        }
    }
})();