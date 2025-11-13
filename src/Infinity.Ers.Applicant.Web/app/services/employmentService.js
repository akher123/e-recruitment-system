(function () {
    'use strict';
    angular.module('app').service('employmentService', ['dataConstants', 'apiHttpService', employmentService]);

    function employmentService(dataConstants, apiHttpService) {
        var service = {
            getEmployments: getEmployments,
            getEmployment: getEmployment,
            saveEmployment: saveEmployment,
            updateEmployment: updateEmployment,
            deleteEmployment: deleteEmployment
        };

        return service;
        function getEmployments() {
            var url = dataConstants.EMPLOYMENT_URL + 'get-employments';
            return apiHttpService.GET(url);
        }

        function getEmployment(employmentId) {
            var url = dataConstants.EMPLOYMENT_URL + 'get-employment?employmentId=' + employmentId;
            return apiHttpService.GET(url);
        }

        function saveEmployment(data) {
            var url = dataConstants.EMPLOYMENT_URL + 'save-employment';
            return apiHttpService.POST(url, data);
        }

        function updateEmployment(employmentId, data) {
            var url = dataConstants.EMPLOYMENT_URL + 'update-employment/' + employmentId;
            return apiHttpService.PUT(url, data);
        }
        
        function deleteEmployment(employmentId) {
            var url = dataConstants.EMPLOYMENT_URL + 'delete-employment/' + employmentId;
            return apiHttpService.DELETE(url);
        }
    }
})();