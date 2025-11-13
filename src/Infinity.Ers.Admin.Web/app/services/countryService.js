(function () {
    'use strict';
    angular.module('app').service('countryService', ['dataConstants', 'apiHttpService', countryService]);
    
    function countryService(dataConstants, apiHttpService) {
        var service = {
            getCountrys: getCountrys,
            getCountry: getCountry,
            saveCountry: saveCountry,
            updateCountry: updateCountry,
            deleteCountry: deleteCountry
        };

        return service;
        function getCountrys(pageSize, pageNumber, searchText) {
            var url = dataConstants.COUNTRY_URL + 'get-countrys?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getCountry(countryId) {
            var url = dataConstants.COUNTRY_URL + 'get-country?countryId=' + countryId;
            return apiHttpService.GET(url);
        }

        function saveCountry(data) {
            var url = dataConstants.COUNTRY_URL + 'save-country';
            return apiHttpService.POST(url, data);
        }

        function updateCountry(countryId, data) {
            var url = dataConstants.COUNTRY_URL + 'update-country/' + countryId;
            return apiHttpService.PUT(url, data);
        }

        function deleteCountry(countryId) {
            var url = dataConstants.COUNTRY_URL + 'delete-country/' + countryId;
            return apiHttpService.DELETE(url);
        }


    }
})();