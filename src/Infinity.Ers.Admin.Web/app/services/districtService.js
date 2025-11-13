(function () {
    'use strict';
    angular.module('app').service('districtService', ['dataConstants', 'apiHttpService', districtService]);

    function districtService(dataConstants, apiHttpService) {
        var service = {
            getDistricts: getDistricts,
            getDistrict: getDistrict,
            saveDistrict: saveDistrict,
            updateDistrict: updateDistrict,
            deleteDistrict: deleteDistrict
        };

        return service;
        function getDistricts(pageSize, pageNumber, searchText) {
            var url = dataConstants.DISTRICT_URL + 'get-districts?pageSize=' + pageSize + "&pageNumber=" + pageNumber + "&searchText="+searchText;
            return apiHttpService.GET(url);
        }

        function getDistrict(districtId) {
            var url = dataConstants.DISTRICT_URL + 'get-district?districtId=' + districtId;
            return apiHttpService.GET(url);
        }

        function saveDistrict(data) {
            var url = dataConstants.DISTRICT_URL + 'save-district';
            return apiHttpService.POST(url, data);
        }

        function updateDistrict(districtId, data) {
            var url = dataConstants.DISTRICT_URL + 'update-district/' + districtId;
            return apiHttpService.PUT(url, data);
        }

        function deleteDistrict(districtId) {
            var url = dataConstants.DISTRICT_URL + 'delete-district/' + districtId;
            return apiHttpService.DELETE(url);
        }


    }
})();