(function () {
    'use strict';
    angular.module('app').service('serviceFeeService', ['dataConstants', 'apiHttpService', serviceFeeService]);

    function serviceFeeService(dataConstants, apiHttpService) {
        var service = {
            getServiceFees: getServiceFees,
            getServiceFee: getServiceFee,
            saveServiceFee: saveServiceFee,
            updateServiceFee: updateServiceFee,
            deleteServiceFee: deleteServiceFee
        };

        return service;
        function getServiceFees(pageSize, pageNumber, searchText) {
            var url = dataConstants.SERVICE_FEE_URL + 'get-service-fees?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getServiceFee(serviceFeeId) {
            var url = dataConstants.SERVICE_FEE_URL + 'get-service-fee?serviceFeeId=' + serviceFeeId;
            return apiHttpService.GET(url);
        }

        function saveServiceFee(data) {
            var url = dataConstants.SERVICE_FEE_URL + 'save-service-fee';
            return apiHttpService.POST(url, data);
        }

        function updateServiceFee(serviceFeeId, data) {
            var url = dataConstants.SERVICE_FEE_URL + 'update-service-fee/' + serviceFeeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteServiceFee(serviceFeeId) {
            var url = dataConstants.SERVICE_FEE_URL + 'delete-service-fee/' + serviceFeeId;
            return apiHttpService.DELETE(url);
        }


    }
})();