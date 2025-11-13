(function () {
    'use strict';
    angular.module('app').service('freedomFighterService', ['dataConstants', 'apiHttpService', freedomFighterService]);

    function freedomFighterService(dataConstants, apiHttpService) {
        var service = {
            getFreedomFighters: getFreedomFighters,
            getFreedomFighter: getFreedomFighter,
            saveFreedomFighter: saveFreedomFighter,
            deleteFreedomFighter: deleteFreedomFighter,
            updateFreedomFighter: updateFreedomFighter
        };

        return service;
        function getFreedomFighters(pageSize, pageNumber,searchText) {
			var url = dataConstants.FREEDOMFIGHTER_URL + 'get-freedom-fighters?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getFreedomFighter(freedomFighterId) {
            var url = dataConstants.FREEDOMFIGHTER_URL + 'get-freedom-fighter?freedomFighterId=' + freedomFighterId;
            return apiHttpService.GET(url);
        }

        function saveFreedomFighter(data) {
            var url = dataConstants.FREEDOMFIGHTER_URL + 'save-freedom-fighter';
            return apiHttpService.POST(url, data);
        }

        function deleteFreedomFighter(freedomFighterId) {
            var url = dataConstants.FREEDOMFIGHTER_URL + 'delete-freedom-fighter/' + freedomFighterId;
            return apiHttpService.DELETE(url);
        }
        function updateFreedomFighter(freedomFighterId, data) {
            var url = dataConstants.FREEDOMFIGHTER_URL + 'update-freedom-fighter/' + freedomFighterId;
            return apiHttpService.PUT(url, data);
        }

    }
})();