

(function () {

    'use strict';

    var controllerId = 'postSubGroupAddController';

    angular.module('app').controller(controllerId, postSubGroupAddController);
    postSubGroupAddController.$inject = ['$routeParams', 'postSubGroupService', 'notificationService', '$location'];

    function postSubGroupAddController(routeParams, postSubGroupService, notificationService, location) {
        var vm = this;
        vm.postSubGroupId = 0;
        vm.title = 'Post Sub Group Add';
        vm.postSubGroup = {};
        vm.postGroups = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.postSubGroupForm = {};

        if (routeParams.postSubGroupId !== undefined && routeParams.postSubGroupId !== '') {
            vm.postSubGroupId = routeParams.postSubGroupId;
          vm.saveButtonTexts = 'Update';
          vm.title = 'Post Sub Group Update';
        }

        Init();
        function Init() {
            postSubGroupService.getPostSubGroup(vm.postSubGroupId).then(function (data) {
                vm.postSubGroup = data.result.postSubGroup;
                vm.postGroups = data.result.postGroups;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.postSubGroupId !== 0) {
                updatePostSubGroup();
            } else {
                insertPostSubGroup();
            }
        }

        function insertPostSubGroup() {
            postSubGroupService.savePostSubGroup(vm.postSubGroup).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updatePostSubGroup() {
            postSubGroupService.updatePostSubGroup(vm.postSubGroupId, vm.postSubGroup).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/post-sub-groups";
            location.path(url);
        }

    }
})();
