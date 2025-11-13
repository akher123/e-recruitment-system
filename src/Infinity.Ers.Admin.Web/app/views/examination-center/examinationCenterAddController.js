(function () {
    'use strict';
    var controllerId = 'examinationCenterAddController';
    angular.module('app').controller(controllerId, examinationCenterAddController);
    examinationCenterAddController.$inject = ['$routeParams', 'examinationCenterService', 'notificationService', '$location'];

    function examinationCenterAddController(routeParams, examinationCenterService, notificationService, location) {
        var vm = this;
        vm.examinationCenterId = 0;
        vm.title = 'Examination Center Add';
        vm.examinationCenter = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.examinationCenterForm = {};

        if (routeParams.examinationCenterId !== undefined && routeParams.examinationCenterId !== '') {
            vm.examinationCenterId = routeParams.examinationCenterId;
            vm.saveButtonText = 'Update';
            vm.title = 'Examination Center Update';
        }

        Init();
        function Init() {
            examinationCenterService.getExaminationCenter(vm.examinationCenterId).then(function (data) {
                vm.examinationCenter = data.result;
                vm.examinationCenterId = vm.examinationCenter.examinationCenterId;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.examinationCenterId > 0) {
                updateExaminationCenter();
            } else {
                insertExaminationCenter();
            }
        }

        function insertExaminationCenter() {
            examinationCenterService.saveExaminationCenter(vm.examinationCenter).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateExaminationCenter() {
            examinationCenterService.updateExaminationCenter(vm.examinationCenterId, vm.examinationCenter).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/examination-centers";
            location.path(url);
        }

    }
})();
