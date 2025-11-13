(function () {
    'use strict';
    angular.module('app').service('postSubGroupService', ['dataConstants', 'apiHttpService', postSubGroupService]);

    function postSubGroupService(dataConstants, apiHttpService) {
        var service = {
            getPostSubGroups: getPostSubGroups,
            getPostSubGroup: getPostSubGroup,
            savePostSubGroup: savePostSubGroup,
            updatePostSubGroup: updatePostSubGroup,
            deletePostSubGroup: deletePostSubGroup
        };
        return service;
        function getPostSubGroups(pageSize, pageNumber, searchText) {
            var url = dataConstants.POST_SUB_GROUP_URL + 'get-post-sub-groups?pageSize=' + pageSize + "&pageNumber=" + pageNumber + "&searchText=" + searchText;
          return apiHttpService.GET(url);
        }
       
        function getPostSubGroup(postSubGroupId) {
            var url = dataConstants.POST_SUB_GROUP_URL + 'get-post-sub-group?postSubGroupId=' + postSubGroupId;
          return apiHttpService.GET(url);
        }

        function savePostSubGroup(data) {
            var url = dataConstants.POST_SUB_GROUP_URL + 'save-post-sub-group';
            return apiHttpService.POST(url, data);
        }

        function updatePostSubGroup(postSubGroupId, data) {
            var url = dataConstants.POST_SUB_GROUP_URL + 'update-post-sub-group/' + postSubGroupId;
            return apiHttpService.PUT(url, data);
        }

        function deletePostSubGroup(postSubGroupId) {
            var url = dataConstants.POST_SUB_GROUP_URL + 'delete-post-sub-group/' + postSubGroupId;
            return apiHttpService.DELETE(url);
        }


    }
})();