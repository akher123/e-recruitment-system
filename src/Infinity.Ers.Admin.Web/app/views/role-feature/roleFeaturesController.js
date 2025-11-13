(function () {

    'use strict';

    var controllerId = 'roleFeaturesController';

    angular.module('app').controller(controllerId, roleFeaturesController);

    roleFeaturesController.$inject = ['$routeParams', 'roleService', '$location', 'notificationService'];

    function roleFeaturesController(routeParams, roleService, location, notificationService) {
        var vm = this;
        vm.title = 'User Role Assign';
        vm.roleFeatures = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.roleFeatureForm = {};
        vm.role = {};
        vm.roleId = '';
        if (routeParams.roleId !== undefined && routeParams.roleId !== '') {
            vm.roleId = routeParams.roleId;
        }

        init();
        function init() {
            roleService.getRoleFeatures(vm.roleId).then(function (data) {
              vm.roleFeatures = data.result.roleFeatures,
              vm.role = data.result.role;
              },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            roleService.updateRoleFeatures(vm.roleId, vm.roleFeatures).then(function (data) {
                    notificationService.displaySuccess("Role Features added successfully");
                    Close();
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = location.url('/roles');
            location.path(url.$$url);
        }
    }
})();
