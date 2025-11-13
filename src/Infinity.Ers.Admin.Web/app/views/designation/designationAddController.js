(function () {

    'use strict';

    var controllerId = 'designationAddController';

    angular.module('app').controller(controllerId, designationAddController);
    designationAddController.$inject = ['$routeParams', 'designationService', 'notificationService', '$location'];

    function designationAddController(routeParams, designationService, notificationService, location) {
        var vm = this;
        vm.designation = {};
        vm.designationId = 0;
        vm.title = 'Designation Add';
        vm.designation = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.designationForm = {};

        if (routeParams.designationId !== undefined && routeParams.designationId !== '') {
            vm.designationId = routeParams.designationId;
            vm.saveButtonText = 'Update';
            vm.title = 'Designation Update';
        }

        Init();
        function Init() {
            designationService.getDesignation(vm.designationId).then(function (data) {
                vm.designation = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.designationId !== 0 && vm.designationId !== '') {
                updateDesignation();
       
            } else {
                insertDesignation();
            }
        }

        function insertDesignation() {
            designationService.saveDesignation(vm.designation).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateDesignation() {
         
            designationService.updateDesignation(vm.designationId, vm.designation).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/designations";
            location.path(url);
        }

    }
})();
