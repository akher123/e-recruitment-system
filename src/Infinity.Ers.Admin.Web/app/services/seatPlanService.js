(function () {
    'use strict';
    angular.module('app').service('seatPlanService', ['dataConstants', 'apiHttpService', seatPlanService]);

    function seatPlanService(dataConstants, apiHttpService) {
        var service = {
            getSeatPlans: getSeatPlans,
            getSeatPlan: getSeatPlan,
            saveSeatPlan: saveSeatPlan,
            updateSeatPlan: updateSeatPlan,
            deleteSeatPlan: deleteSeatPlan,
            getCircularDetailByCircular: getCircularDetailByCircular,
            getDistrictsByDivision: getDistrictsByDivision,
            getUpazilaByDistrict: getUpazilaByDistrict,
            getExamInstitutionByUpazila: getExamInstitutionByUpazila,
            downloadSeatPlanReport: downloadSeatPlanReport
        };

        return service;
        function getSeatPlans(pageSize, pageNumber, searchString) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-seat-plans?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchString;
            return apiHttpService.GET(url);
        }

        function getSeatPlan(seatPlanId) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-seat-plan?seatPlanId=' + seatPlanId;
            return apiHttpService.GET(url);
        }

        function saveSeatPlan(data) {
            var url = dataConstants.SEAT_PLAN_URL + 'save-seat-plan';
            return apiHttpService.POST(url, data);
        }

        function updateSeatPlan(seatPlanId, data) {
            var url = dataConstants.SEAT_PLAN_URL + 'update-seat-plan/' + seatPlanId;
            return apiHttpService.PUT(url, data);
        }

        function deleteSeatPlan(seatPlanId) {
            var url = dataConstants.SEAT_PLAN_URL + 'delete-seat-plan/' + seatPlanId;
            return apiHttpService.DELETE(url);
        }


        function getCircularDetailByCircular(circularId) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-circular-detail-select-models/' + circularId;
            return apiHttpService.GET(url);
        }


        function getDistrictsByDivision(divisionId) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-district-select-models/' + divisionId;
            return apiHttpService.GET(url);
        }

        function getUpazilaByDistrict(districtId) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-upazila-select-models/' + districtId;
            return apiHttpService.GET(url);
        }

        function getExamInstitutionByUpazila(upazilaId) {
            var url = dataConstants.SEAT_PLAN_URL + 'get-exam-institution-select-models/' + upazilaId;
            return apiHttpService.GET(url);
        }

        function downloadSeatPlanReport() {
            return dataConstants.SEAT_PLAN_URL + 'download-seat-plan';
        }
    }
})();