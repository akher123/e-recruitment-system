

(function () {

    'use strict';

    var controllerId = 'upazillaAddController';
    angular.module('app').controller(controllerId, upazillaAddController);
    upazillaAddController.$inject = ['$routeParams', 'upazillaService', 'notificationService', '$location'];

    function upazillaAddController(routeParams, upazillaService, notificationService, location) {
        var vm = this;
        vm.upazillaId = 0;
        vm.divissionId = 0;
        vm.title = 'Upazila Add';
        vm.upazilla = {};
        vm.districts = [];
        vm.divissions = [];
        vm.getDistrictByDivission = getDistrictByDivission;
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.upazillaForm = {};

        if (routeParams.upazillaId !== undefined && routeParams.upazillaId !== '') {
            vm.upazillaId = routeParams.upazillaId;
          vm.saveButtonText = 'Update';
          vm.title = 'Upazilla Update';
        }

        Init();
        function Init() {
            upazillaService.getUpazilla(vm.upazillaId).then(function (data) {
                vm.districts = data.result.districts;
                vm.divissions = data.result.divissions;
                vm.upazilla = data.result.upazilla;
                vm.divissionId = data.result.divissionId;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.upazillaId > 0) {
                updateUpazilla();
            } else {
                insertUpazilla();
            }
        }

        function insertUpazilla() {
            upazillaService.saveUpazilla(vm.upazilla).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateUpazilla() {
            upazillaService.updateUpazilla(vm.upazillaId, vm.upazilla).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/upazillas";
            location.path(url);
        }
        function getDistrictByDivission(divissionId) {
            upazillaService.getDistrictsByDivission(divissionId).then(function (data) {
                vm.districts = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
