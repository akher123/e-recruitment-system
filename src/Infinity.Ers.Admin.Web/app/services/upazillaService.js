(function () {
    'use strict';
    angular.module('app').service('upazillaService', ['dataConstants', 'apiHttpService', upazillaService]);

    function upazillaService(dataConstants, apiHttpService) {
        var service = {
            getUpazillas: getUpazillas,
            getUpazilla: getUpazilla,
            saveUpazilla: saveUpazilla,
            updateUpazilla: updateUpazilla,
            deleteUpazilla: deleteUpazilla,
            getDistrictsByDivission: getDistrictsByDivission
        };

        return service;
        function getUpazillas(pageSize, pageNumber, searchText) {
            var url = dataConstants.UPAZILLA_URL + 'get-upazillas?pageSize=' + pageSize + "&pageNumber=" + pageNumber + "&searchText="+searchText;
            return apiHttpService.GET(url);
        }

        function getUpazilla(upazillaId) {
            var url = dataConstants.UPAZILLA_URL + 'get-upazilla?upazillaId=' + upazillaId;
            return apiHttpService.GET(url);
        }

        function saveUpazilla(data) {
            var url = dataConstants.UPAZILLA_URL + 'save-upazilla';
            return apiHttpService.POST(url, data);
        }

        function updateUpazilla(upazillaId, data) {
            var url = dataConstants.UPAZILLA_URL + 'update-upazilla/' + upazillaId;
            return apiHttpService.PUT(url, data);
        }

        function deleteUpazilla(upazillaId) {
            var url = dataConstants.UPAZILLA_URL + 'delete-upazilla/' + upazillaId;
            return apiHttpService.DELETE(url);
        }
        function getDistrictsByDivission(divissionId) {
            var url = dataConstants.UPAZILLA_URL + 'get-district-select-models/' + divissionId;
            return apiHttpService.GET(url);
        }

    }
})();