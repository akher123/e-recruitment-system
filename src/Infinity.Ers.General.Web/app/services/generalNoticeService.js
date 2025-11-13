(function () {
    'use strict';
    angular.module('app').service('generalNoticeService', ['dataConstants', 'apiHttpService', generalNoticeService]);

    function generalNoticeService(dataConstants, apiHttpService) {
        var service = {
            getGetNoticeGroups: getGetNoticeGroups,
            getGetNoticeDetails: getGetNoticeDetails,
            downloadNoticeFile: downloadNoticeFile
        };

        return service;
        function getGetNoticeGroups() {
            var url = dataConstants.GENERALHOME_URL + 'get-notice-groups';
            return apiHttpService.GET(url);
        }

        function getGetNoticeDetails(noticeSubGroupId) {
            var url = dataConstants.GENERALHOME_URL + 'get-notice-details?noticeSubGroupId=' + noticeSubGroupId;
            return apiHttpService.GET(url);
        }
        function downloadNoticeFile(fileName) {
            return dataConstants.GENERALHOME_URL + 'download-notice-file/' + fileName;
        }

    }
})();