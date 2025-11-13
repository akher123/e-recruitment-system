(function () {
    'use strict';
    angular.module('app').service('employmentTypeService', ['dataConstants', 'apiHttpService', employmentTypeService]);

    function employmentTypeService(dataConstants, apiHttpService) {
        var service = {
            getEmploymentTypes: getEmploymentTypes,
            getEmploymentType: getEmploymentType,
            saveEmploymentType: saveEmploymentType,
            updateEmploymentType: updateEmploymentType,
            deleteEmploymentType: deleteEmploymentType
        };

        return service;
        function getEmploymentTypes(pageSize, pageNumber,searchText) {
			var url = dataConstants.EMPLOYMENT_TYPE_URL + 'get-employment-types?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getEmploymentType(employmentTypeId) {
            var url = dataConstants.EMPLOYMENT_TYPE_URL + 'get-employment-type?employmentTypeId=' + employmentTypeId;
            return apiHttpService.GET(url);
        }

        function saveEmploymentType(data) {
            var url = dataConstants.EMPLOYMENT_TYPE_URL + 'save-employment-type';
            return apiHttpService.POST(url, data);
        }

        function updateEmploymentType(employmentTypeId, data) {
            var url = dataConstants.EMPLOYMENT_TYPE_URL + 'update-employment-type/' + employmentTypeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteEmploymentType(employmentTypeId) {
            var url = dataConstants.EMPLOYMENT_TYPE_URL + 'delete-employment-type/' + employmentTypeId;
            return apiHttpService.DELETE(url);
        }


    }
})();