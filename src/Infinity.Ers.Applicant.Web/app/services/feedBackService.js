(function () {
    'use strict';
    angular.module('app').service('feedBackService', ['dataConstants', 'apiHttpService', feedBackService]);

    function feedBackService(dataConstants, apiHttpService) {
        var service = {
            getFeedBacks: getFeedBacks,
            save:save
        };
        return service;
        function getFeedBacks() {
            var url = dataConstants.FEEDBACK_URL + 'get-feed-backs';
            return apiHttpService.GET(url);
        }

        function save(data) {
            var url = dataConstants.FEEDBACK_URL + 'save-feed-back';
            return apiHttpService.POST(url, data);
        }
    }
})();