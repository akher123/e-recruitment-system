(function () {
    'use strict';
    angular.module('app').service('noticeSubGroupService', ['dataConstants', 'apiHttpService', noticeSubGroupService]);

    function noticeSubGroupService(dataConstants, apiHttpService) {
        var service = {
            getNoticeSubGroups: getNoticeSubGroups,
            getNoticeSubGroup: getNoticeSubGroup,
            saveNoticeSubGroup: saveNoticeSubGroup,
            updateNoticeSubGroup: updateNoticeSubGroup,
            deleteNoticeSubGroup: deleteNoticeSubGroup
        };

        return service;
        function getNoticeSubGroups(pageSize, pageNumber, searchText) {
            var url = dataConstants.NOTICE_SUB_GROUP_URL + 'get-notice-sub-groups?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getNoticeSubGroup(noticeSubGroupId) {
            var url = dataConstants.NOTICE_SUB_GROUP_URL + 'get-notice-sub-group?noticeSubGroupId=' + noticeSubGroupId;
            return apiHttpService.GET(url);
        }

        function saveNoticeSubGroup(data) {
            var url = dataConstants.NOTICE_SUB_GROUP_URL + 'save-notice-sub-group';
            return apiHttpService.POST(url, data);
        }

        function updateNoticeSubGroup(noticeSubGroupId, data) {
            var url = dataConstants.NOTICE_SUB_GROUP_URL + 'update-notice-sub-group/' + noticeSubGroupId;
            return apiHttpService.PUT(url, data);
        }

        function deleteNoticeSubGroup(noticeSubGroupId) {
            var url = dataConstants.NOTICE_SUB_GROUP_URL + 'delete-notice-sub-group/' + noticeSubGroupId;
            return apiHttpService.DELETE(url);
        }
    }
})();