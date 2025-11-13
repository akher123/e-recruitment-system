(function () {

    'use strict';

    var controllerId = 'organizationAddController';

    angular.module('app').controller(controllerId, organizationAddController);
    organizationAddController.$inject = ['$routeParams', 'organizationService', 'notificationService', '$location'];

    function organizationAddController(routeParams, organizationService, notificationService, location) {
        var vm = this;
        vm.organizationId = 0;
        vm.title = 'Organization Add';
        vm.organization = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.organizationForm = {};

        if (routeParams.organizationId !== undefined && routeParams.organizationId !== '') {
            vm.organizationId = routeParams.organizationId;
            vm.saveButtonText = 'Update';
            vm.title = 'Organization Update';
        }

        Init();
        function Init() {
            organizationService.getOrganization(vm.organizationId).then(function (data) {
                vm.organization = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.organizationId !== 0 && vm.organizationId !== '') {
                updateOrganization();
            } else {
                insertOrganization();
            }
        }

        function insertOrganization() {
            organizationService.saveOrganization(vm.organization).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateOrganization() {
            organizationService.updateOrganization(vm.organizationId, vm.organization).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/organizations";
            location.path(url);
        }

    }
})();
