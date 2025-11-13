(function () {
    'use strict';
    angular.module('app').service('postService', ['dataConstants', 'apiHttpService', postService]);

    function postService(dataConstants, apiHttpService) {
        var service = {
            getPosts: getPosts,
            getPost: getPost,
            savePost: savePost,
            updatePost: updatePost,
            deletePost: deletePost,
            getPostSubGroups: getPostSubGroups
        };

        return service;
        function getPosts(pageSize, pageNumber, searchText) {
            var url = dataConstants.POST_URL + 'get-posts?ps=' + pageSize + "&pn=" + pageNumber + "&qs="+searchText;
            return apiHttpService.GET(url);
        }

        function getPost(postId) {
            var url = dataConstants.POST_URL + 'get-post?postId=' + postId;
            return apiHttpService.GET(url);
        }

        function savePost(data) {
            var url = dataConstants.POST_URL + 'save-post';
            return apiHttpService.POST(url, data);
        }

        function updatePost(postId, data) {
            var url = dataConstants.POST_URL + 'update-post/' + postId;
            return apiHttpService.PUT(url, data);
        }

        function deletePost(postId) {
            var url = dataConstants.POST_URL + 'delete-post/' + postId;
            return apiHttpService.DELETE(url);
        }
        function getPostSubGroups(postGroupId) {
            var url = dataConstants.POST_URL + 'get-post-sub-group-select-models/' + postGroupId;
            return apiHttpService.GET(url);
        }

    }
})();