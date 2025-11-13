(function () {
    'use strict';
    angular.module('app').service('feedBackService', ['dataConstants', 'apiHttpService', feedBackService]);

    function feedBackService(dataConstants, apiHttpService) {
        var service = {
            getFeedBacks: getFeedBacks
        };

        return service;
        function getFeedBacks() {
            var url = dataConstants.FEEDBACK_URL + 'get-user-feed-backs' ;
            return apiHttpService.GET(url);
        }
    }
})();