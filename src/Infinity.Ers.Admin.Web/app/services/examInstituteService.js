(function () {
    'use strict';
    angular.module('app').service('examInstituteService', ['dataConstants', 'apiHttpService', examInstituteService]);

    function examInstituteService(dataConstants, apiHttpService) {
        var service = {
            getExamInstitutes: getExamInstitutes,
            getExamInstitute: getExamInstitute,
            saveExamInstitute: saveExamInstitute,
            updateExamInstitute: updateExamInstitute,
            deleteExamInstitute: deleteExamInstitute,
            getDistrictsByDivission: getDistrictsByDivission,
            getUpazilasByDistrict: getUpazilasByDistrict
        };

        return service;
        function getExamInstitutes(pageSize, pageNumber, searchText) {
          
            var url = dataConstants.EXAM_INSTITUTE_URL + 'get-exam-institutes?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getExamInstitute(examInstituteId) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'get-exam-institute?examInstituteId=' + examInstituteId;
            return apiHttpService.GET(url);
        }

        function saveExamInstitute(data) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'save-exam-institute';
            return apiHttpService.POST(url, data);
        }

        function updateExamInstitute(examInstituteId, data) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'update-exam-institute/' + examInstituteId;
            return apiHttpService.PUT(url, data);
        }

        function deleteExamInstitute(examInstituteId) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'delete-exam-institute/' + examInstituteId;
            return apiHttpService.DELETE(url);
        }
        function getDistrictsByDivission(divisionId) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'get-district-select-models/' + divisionId;
            return apiHttpService.GET(url);
        }
        

        function getUpazilasByDistrict(districtId) {
            var url = dataConstants.EXAM_INSTITUTE_URL + 'get-upazila-select-models/' + districtId;
            return apiHttpService.GET(url);
        }

    }
})();