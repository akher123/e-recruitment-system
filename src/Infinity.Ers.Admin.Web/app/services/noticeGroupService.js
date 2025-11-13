(function () {
    'use strict';
    angular.module('app').service('noticeGroupService', ['dataConstants', 'apiHttpService', noticeGroupService]);

    function noticeGroupService(dataConstants, apiHttpService) {
        var service = {
            getNoticeGroups: getNoticeGroups,
            getNoticeGroup: getNoticeGroup,
            saveNoticeGroup: saveNoticeGroup,
            updateNoticeGroup: updateNoticeGroup,
            deleteNoticeGroup: deleteNoticeGroup
        };

        return service;
        function getNoticeGroups(pageSize, pageNumber, searchText) {
            var url = dataConstants.NOTICE_GROUP_URL + 'get-notice-groups?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getNoticeGroup(noticeGroupId) {
            var url = dataConstants.NOTICE_GROUP_URL + 'get-notice-group?noticeGroupId=' + noticeGroupId;
            return apiHttpService.GET(url);
        }

        function saveNoticeGroup(data) {
            var url = dataConstants.NOTICE_GROUP_URL + 'save-notice-group';
            return apiHttpService.POST(url, data);
        }

        function updateNoticeGroup(noticeGroupId, data) {
            var url = dataConstants.NOTICE_GROUP_URL + 'update-notice-group/' + noticeGroupId;
            return apiHttpService.PUT(url, data);
        }

        function deleteNoticeGroup(noticeGroupId) {
            var url = dataConstants.NOTICE_GROUP_URL + 'delete-notice-group/' + noticeGroupId;
            return apiHttpService.DELETE(url);
        }


    }
})();