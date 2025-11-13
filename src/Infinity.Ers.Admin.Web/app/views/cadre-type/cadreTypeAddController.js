

(function () {

    'use strict';

    var controllerId = 'cadreTypeAddController';

    angular.module('app').controller(controllerId, cadreTypeAddController);
    cadreTypeAddController.$inject = ['$routeParams', 'cadreTypeService', 'notificationService', '$location'];

    function cadreTypeAddController(routeParams, cadreTypeService, notificationService, location) {
        var vm = this;
        vm.cadreTypeId = 0;
        vm.title = 'Cadre Type Add';
        vm.cadreType = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.cadreTypeForm = {};
     
        vm.circularTypes = [{ text: "Cadre", value: 1 }, { text: "Non Cadre", value: 2 }];;
        if (routeParams.cadreTypeId !== undefined && routeParams.cadreTypeId !== '') {
            vm.cadreTypeId = routeParams.cadreTypeId;
            vm.saveButtonText = 'Update';
            vm.title = 'Cadre Type Update';
        }

        Init();
        function Init() {
            cadreTypeService.getCadreType(vm.cadreTypeId).then(function (data) {
                vm.cadreType = data.result.cadreType;
              
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.cadreTypeId !== 0) {
                updateCadreType();
            } else {
                insertCadreType();
            }
        }

        function insertCadreType() {
            cadreTypeService.saveCadreType(vm.cadreType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateCadreType() {
            cadreTypeService.updateCadreType(vm.cadreTypeId, vm.cadreType).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/cadre-types";
            location.path(url);
        }

    }
})();
