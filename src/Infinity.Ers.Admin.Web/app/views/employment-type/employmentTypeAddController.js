(function () {
    'use strict';
    var controllerId = 'employmentTypeAddController';
    angular.module('app').controller(controllerId, employmentTypeAddController);
    employmentTypeAddController.$inject = ['$routeParams', 'employmentTypeService', 'notificationService', '$location'];

    function employmentTypeAddController(routeParams, employmentTypeService, notificationService, location) {
        var vm = this;
        vm.employmentTypeId = 0;
        vm.title = 'EmploymentType Add';
        vm.employmentType = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.employmentTypeForm = {};

        if (routeParams.employmentTypeId !== undefined && routeParams.employmentTypeId !== '') {
            vm.employmentTypeId = routeParams.employmentTypeId;
            vm.saveButtonText = 'Update';
            vm.title = 'EmploymentType Update';
        }

        Init();
        function Init() {
            employmentTypeService.getEmploymentType(vm.employmentTypeId).then(function (data) {
                vm.employmentType = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.employmentTypeId !== 0 && vm.employmentTypeId !== '') {
                updateEmploymentType();
            } else {
                insertEmploymentType();
            }
        }

        function insertEmploymentType() {
            employmentTypeService.saveEmploymentType(vm.employmentType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateEmploymentType() {
            employmentTypeService.updateEmploymentType(vm.employmentTypeId, vm.employmentType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/employment-types";
            location.path(url);
        }

    }
})();
