

(function () {

    'use strict';

    var controllerId = 'divissionAddController';

    angular.module('app').controller(controllerId, divissionAddController);
    divissionAddController.$inject = ['$routeParams', 'divissionService', 'notificationService', '$location'];

    function divissionAddController(routeParams, divissionService, notificationService, location) {
        var vm = this;
        vm.divissionId = 0;
        vm.title = 'Division Add';
        vm.divission = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.divissionForm = {};

        if (routeParams.divissionId !== undefined && routeParams.divissionId !== '') {
          vm.divissionId = routeParams.divissionId;
          vm.saveButtonText = 'Update';
          vm.title = 'Divission Update';
        }

        Init();
        function Init() {
            divissionService.getDivission(vm.divissionId).then(function (data) {
                vm.divission = data.result;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.divissionId !== 0) {
                updateDivission();
            } else {
                insertDivission();
            }
        }

        function insertDivission() {
            divissionService.saveDivission(vm.divission).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateDivission() {
            divissionService.updateDivission(vm.divissionId, vm.divission).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/divissions";
            location.path(url);
        }

    }
})();
