(function () {
    'use strict';
    angular.module('app').service('noticeDetailService', ['dataConstants', 'apiHttpService', noticeDetailService]);

    function noticeDetailService(dataConstants, apiHttpService) {
        var service = {
            getNoticeDetails: getNoticeDetails,
            getNoticeDetail: getNoticeDetail,
            saveNoticeDetail: saveNoticeDetail,
            updateNoticeDetail: updateNoticeDetail,
            deleteNoticeDetail: deleteNoticeDetail,
            uplaodFileUrl: uplaodFileUrl,
            getDownlaodFileUrl: getDownlaodFileUrl 
        };

        return service;
        function getNoticeDetails(noticeSubGroupId, noticeGroupId) {
            var url = dataConstants.NOTICE_DETAIL_URL + 'get-notice-details?noticeSubGroupId=' + noticeSubGroupId + '&noticeGroupId=' + noticeGroupId;
            return apiHttpService.GET(url);
        }

        function getNoticeDetail(noticeId, noticeSubGroupId, noticeGroupId) {
            var url = dataConstants.NOTICE_DETAIL_URL + 'get-notice-detail?noticeId=' + noticeId + '&noticeSubGroupId=' + noticeSubGroupId + '&noticeGroupId=' + noticeGroupId;
            return apiHttpService.GET(url);
        }

        function saveNoticeDetail(data) {
            var url = dataConstants.NOTICE_DETAIL_URL + 'save-notice-detail';
            return apiHttpService.POST(url, data);
        }

        function updateNoticeDetail(noticeId, data) {
            var url = dataConstants.NOTICE_DETAIL_URL + 'update-notice-detail/' + noticeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteNoticeDetail(noticeId) {
            var url = dataConstants.NOTICE_DETAIL_URL + 'delete-notice-detail/' + noticeId;
            return apiHttpService.DELETE(url);
        }

        function uplaodFileUrl() {
            var url = dataConstants.Upload_FILE_URL + 'upload-file';
            return url;
        }

        function getDownlaodFileUrl(fileName) {
            return dataConstants.NOTICE_DETAIL_URL + 'download-file/' + fileName;
        }
    }
})();