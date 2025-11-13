

(function () {

    'use strict';

    var controllerId = 'maritalTypeAddController';

    angular.module('app').controller(controllerId, maritalTypeAddController);
    maritalTypeAddController.$inject = ['$routeParams', 'maritalTypeService', 'notificationService', '$location'];

    function maritalTypeAddController(routeParams, maritalTypeService, notificationService, location) {
        var vm = this;
        vm.maritalTypeId = 0;
        vm.title = 'MaritalType Add';
        vm.maritalType = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.maritalTypeTypeForm = {};

        if (routeParams.maritalTypeId !== undefined && routeParams.maritalTypeId !== '') {
            vm.maritalTypeId = routeParams.maritalTypeId;
            vm.saveButtonText = 'Update';
            vm.title = 'Marital Type Update';
        }

        Init();
        function Init() {
            maritalTypeService.getMaritalType(vm.maritalTypeId).then(function (data) {
                vm.maritalType = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.maritalTypeId !== 0 && vm.maritalTypeId !== '') {
                updateMaritalType();
            } else {
                insertMaritalType();
            }
        }

        function insertMaritalType() {
            maritalTypeService.saveMaritalType(vm.maritalType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateMaritalType() {
            maritalTypeService.updateMaritalType(vm.maritalTypeId, vm.maritalType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/marital-types";
            location.path(url);
        }

    }
})();
