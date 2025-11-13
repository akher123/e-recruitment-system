

(function () {

    'use strict';

    var controllerId = 'postAddController';
    angular.module('app').controller(controllerId, postAddController);
    postAddController.$inject = ['$routeParams', 'postService', 'notificationService', '$location'];

    function postAddController(routeParams, postService, notificationService, location) {
        var vm = this;
        vm.postId = 0;
        vm.postGroupId = 0;
        vm.title = 'Post Add';
        vm.post = {};
        vm.postGroups = [];
        vm.postSubGroups = [];
        vm.grades = [];
        vm.getPostSubGroups = getPostSubGroups;
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.postForm = {};

        if (routeParams.postId !== undefined && routeParams.postId !== '') {
          vm.postId = routeParams.postId;
          vm.saveButtonText = 'Update';
          vm.title = 'Post Update';
        }

        Init();
        function Init() {
            postService.getPost(vm.postId).then(function (data) {
                vm.post = data.result.post;
                vm.postGroupId = vm.postId>0?vm.post.postSubGroup.postGroup.postGroupId:0;
                vm.postSubGroups = data.result.postSubGroups;
                vm.postGroups = data.result.postGroups;
                vm.grades = data.result.grades;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.postId > 0) {
                updatePost();
            } else {
                insertPost();
            }
        }

        function insertPost() {
            postService.savePost(vm.post).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updatePost() {
            postService.updatePost(vm.postId, vm.post).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/posts";
            location.path(url);
        }
        function getPostSubGroups(postGroupId) {
            postService.getPostSubGroups(postGroupId).then(function (data) {
                vm.postSubGroups = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
