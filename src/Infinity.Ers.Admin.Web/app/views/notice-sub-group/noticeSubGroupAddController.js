(function () {

    'use strict';

    var controllerId = 'noticeSubGroupAddController';

    angular.module('app').controller(controllerId, noticeSubGroupAddController);
    noticeSubGroupAddController.$inject = ['$routeParams', 'noticeSubGroupService', 'notificationService', '$location'];

    function noticeSubGroupAddController(routeParams, noticeSubGroupService, notificationService, location) {
        var vm = this;
        vm.noticeSubGroupId = 0;
        vm.title = 'Notice Summary Add';
        vm.noticeSubGroup = {};
        vm.noticeGroups = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.noticeSubGroupForm = {};

        if (routeParams.noticeSubGroupId !== undefined && routeParams.noticeSubGroupId !== '') {
            vm.noticeSubGroupId = routeParams.noticeSubGroupId;
            vm.saveButtonText = 'Update';
            vm.title = 'Notice Group Update';
        }

        Init();
        function Init() {
            noticeSubGroupService.getNoticeSubGroup(vm.noticeSubGroupId).then(function (data) {
                vm.noticeSubGroup = data.result.noticeSubGroup;
                vm.noticeGroups = data.result.noticeGroups;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.noticeSubGroupId !== 0 && vm.noticeSubGroupId !== '') {
                updateNoticeSubGroup();
            } else {
                insertNoticeSubGroup();
            }
        }

        function insertNoticeSubGroup() {
            noticeSubGroupService.saveNoticeSubGroup(vm.noticeSubGroup).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateNoticeSubGroup() {
            noticeSubGroupService.updateNoticeSubGroup(vm.noticeSubGroupId, vm.noticeSubGroup).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function close() {
            var url = "/notice-sub-groups";
            location.path(url);
        }
    }
})();
