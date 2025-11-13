(function () {
    'use strict';
    angular.module('app').service('postGroupService', ['dataConstants', 'apiHttpService', postGroupService]);

    function postGroupService(dataConstants, apiHttpService) {
        var service = {
            getPostGroups: getPostGroups,
            getPostGroup: getPostGroup,
            savePostGroup: savePostGroup,
            updatePostGroup: updatePostGroup,
            deletePostGroup: deletePostGroup
        };
        return service;
        function getPostGroups(pageSize, pageNumber, searchText) {
            var url = dataConstants.POST_GROUP_URL + 'get-post-groups?pageSize=' + pageSize + "&pageNumber=" + pageNumber + "&searchText=" + searchText;
          return apiHttpService.GET(url);
        }
       
        function getPostGroup(postGroupId) {
            var url = dataConstants.POST_GROUP_URL + 'get-post-group?postGroupId=' + postGroupId;
          return apiHttpService.GET(url);
        }

        function savePostGroup(data) {
            var url = dataConstants.POST_GROUP_URL + 'save-post-group';
            return apiHttpService.POST(url, data);
        }

        function updatePostGroup(postGroupId, data) {
            var url = dataConstants.POST_GROUP_URL + 'update-post-group/' + postGroupId;
            return apiHttpService.PUT(url, data);
        }

        function deletePostGroup(postGroupId) {
            var url = dataConstants.POST_GROUP_URL + 'delete-post-group/' + postGroupId;
            return apiHttpService.DELETE(url);
        }


    }
})();