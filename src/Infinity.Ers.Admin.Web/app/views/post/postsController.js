(function () {

    'use strict';

    var controllerId = 'postsController';
    angular.module('app').controller(controllerId, postsController);
    postsController.$inject = ['$routeParams', 'postService', 'notificationService', '$location'];

    function postsController($routeParams, postService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.posts = [];
        vm.addPost = addPost;
        vm.addPostSubjects = addPostSubjects;
        vm.updatePost = updatePost;
        vm.deletePost = deletePost;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            postService.getPosts(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.posts = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addPost() {
            var url = "/post-create";
            location.path(url);
        }
        function addPostSubjects(post) {
            var url = location.url('/post-subjects/' + post.postId);
            location.path(url.$$url);
        }
        function updatePost(post) {
            var url = location.url('/post-modify/' + post.postId);
            location.path(url.$$url);
        }

        function deletePost(post) {
            postService.deletePost(post.postId).then(function (data) {
                init();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });

        }

        function pageChanged() {
            var url = location.url('/posts');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

    }

})();
