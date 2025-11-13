(function () {
    'use strict';
    var controllerId = 'ministryAddController';
    angular.module('app').controller(controllerId, ministryAddController);
    ministryAddController.$inject = ['$routeParams', 'ministryService', 'notificationService', '$location'];

    function ministryAddController(routeParams, ministryService, notificationService, location) {
        var vm = this;
        vm.ministryId = 0;
        vm.title = 'Ministry Add';
        vm.ministry = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.ministryForm = {};

        if (routeParams.ministryId !== undefined && routeParams.ministryId !== '') {
            vm.ministryId = routeParams.ministryId;
            vm.saveButtonText = 'Update';
            vm.title = 'Ministry Update';
        }

        Init();
        function Init() {
            ministryService.getMinistry(vm.ministryId).then(function (data) {
                vm.ministry = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.ministryId !== 0 && vm.ministryId !== '') {
                updateMinistry();
            } else {
                insertMinistry();
            }
        }

        function insertMinistry() {
            ministryService.saveMinistry(vm.ministry).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateMinistry() {
            ministryService.updateMinistry(vm.ministryId, vm.ministry).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/ministries";
            location.path(url);
        }

    }
})();
