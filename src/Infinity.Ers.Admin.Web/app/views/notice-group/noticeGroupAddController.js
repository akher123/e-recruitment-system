(function () {

    'use strict';

    var controllerId = 'noticeGroupAddController';

    angular.module('app').controller(controllerId, noticeGroupAddController);
    noticeGroupAddController.$inject = ['$routeParams', 'noticeGroupService', 'notificationService', '$location'];

    function noticeGroupAddController(routeParams, noticeGroupService, notificationService, location) {
        var vm = this;
        vm.noticeGroupId = 0;
        vm.title = 'Notice Add';
        vm.noticeGroup = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.noticeGroupForm = {};

        if (routeParams.noticeGroupId !== undefined && routeParams.noticeGroupId !== '') {
            vm.noticeGroupId = routeParams.noticeGroupId;
            vm.saveButtonText = 'Update';
            vm.title = 'Notice Detail Update';
        }

        Init();
        function Init() {
            noticeGroupService.getNoticeGroup(vm.noticeGroupId).then(function (data) {
                vm.noticeGroup = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.noticeGroupId !== 0 && vm.noticeGroupId !== '') {
                updateNoticeGroup();
            } else {
                insertNoticeGroup();
            }
        }

        function insertNoticeGroup() {
            noticeGroupService.saveNoticeGroup(vm.noticeGroup).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateNoticeGroup() {
            noticeGroupService.updateNoticeGroup(vm.noticeGroupId, vm.noticeGroup).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/notice-groups";
            location.path(url);
        }

    }
})();
