

(function () {

    'use strict';

    var controllerId = 'postGroupAddController';

    angular.module('app').controller(controllerId, postGroupAddController);
    postGroupAddController.$inject = ['$routeParams', 'postGroupService', 'notificationService', '$location'];

    function postGroupAddController(routeParams, postGroupService, notificationService, location) {
        var vm = this;
        vm.postGroupId = 0;
        vm.title = 'Post Group Add';
        vm.postGroup = {};
        vm.cadreTypes = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.postGroupForm = {};

        if (routeParams.postGroupId !== undefined && routeParams.postGroupId !== '') {
          vm.postGroupId = routeParams.postGroupId;
          vm.saveButtonText = 'Update';
          vm.title = 'Post Group Update';
        }

        Init();
        function Init() {
            postGroupService.getPostGroup(vm.postGroupId).then(function (data) {
                vm.postGroup = data.result.postGroup;
                vm.cadreTypes = data.result.cadreTypes;
                console.log(data);
            
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.postGroupId !== 0) {
                updatePostGroup();
            } else {
                insertPostgroup();
            }
        }

        function insertPostgroup() {
            postGroupService.savePostGroup(vm.postGroup).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updatePostGroup() {
            postGroupService.updatePostGroup(vm.postGroupId, vm.postGroup).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/post-groups";
            location.path(url);
        }

    }
})();
