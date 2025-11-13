(function () {
    'use strict';
    angular.module('app').service('divissionService', ['dataConstants', 'apiHttpService', divissionService]);

    function divissionService(dataConstants, apiHttpService) {
        var service = {
            getDivissions: getDivissions,
            getDivission: getDivission,
            saveDivission: saveDivission,
            updateDivission: updateDivission,
            deleteDivission: deleteDivission
        };

        return service;
		function getDivissions(pageSize, pageNumber, searchText) {
			var url = dataConstants.DIVISSION_URL + 'get-divissions?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getDivission(divissionId) {
            var url = dataConstants.DIVISSION_URL + 'get-divission?divissionId=' + divissionId;
            return apiHttpService.GET(url);
        }

        function saveDivission(data) {
            var url = dataConstants.DIVISSION_URL + 'save-divission';
            return apiHttpService.POST(url, data);
        }

        function updateDivission(divissionId, data) {
            var url = dataConstants.DIVISSION_URL + 'update-divission/' + divissionId;
            return apiHttpService.PUT(url, data);
        }

        function deleteDivission(divissionId) {
            var url = dataConstants.DIVISSION_URL + 'delete-divission/' + divissionId;
            return apiHttpService.DELETE(url);
        }


    }
})();