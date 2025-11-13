(function () {
    'use strict';
    angular.module('app').service('cadreTypeService', ['dataConstants', 'apiHttpService', cadreTypeService]);
    function cadreTypeService(dataConstants, apiHttpService) {
        var service = {
            getCadreTypes: getCadreTypes,
            getCadreType: getCadreType,
            saveCadreType: saveCadreType,
            updateCadreType: updateCadreType,
            deleteCadreType: deleteCadreType
        };

        return service;
        function getCadreTypes() {
            var url = dataConstants.CADRE_TYPE_URL + 'get-cadre-types';
            return apiHttpService.GET(url);
        }

        function getCadreType(cadreTypeId) {
            var url = dataConstants.CADRE_TYPE_URL + 'get-cadre-type?cadreTypeId=' + cadreTypeId;
            return apiHttpService.GET(url);
        }

        function saveCadreType(data) {
            var url = dataConstants.CADRE_TYPE_URL + 'save-cadre-type';
            return apiHttpService.POST(url, data);
        }

        function updateCadreType(cadreTypeId, data) {
            var url = dataConstants.CADRE_TYPE_URL + 'update-cadre-type/' + cadreTypeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteCadreType(cadreTypeId) {
            var url = dataConstants.CADRE_TYPE_URL + 'delete-cadre-type/' + cadreTypeId;
            return apiHttpService.DELETE(url);
        }


    }
})();