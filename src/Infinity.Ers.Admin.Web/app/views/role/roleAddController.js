(function () {

    'use strict';

    var controllerId = 'RoleAddController';

    angular.module('app').controller(controllerId, roleAddController);

    roleAddController.$inject = ['$routeParams', 'roleService', '$location', 'notificationService'];

    function roleAddController(routeParams, roleService, location, notificationService) {

        var vm = this;
    
        vm.title = 'Roll Add';
        vm.role = {};
        vm.saveButtonText = 'Save';
        vm.save = Save;
        vm.close = Close;
        vm.roleForm = {};
        vm.roleId = '';

        vm.searchText = '';
     
        vm.pageSize = 10;
        vm.pageNumber = 1;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }

        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }

        if (routeParams.roleId !== undefined && routeParams.roleId !== '') {
          vm.roleId = routeParams.roleId;
            vm.saveButtonText = 'Update';
            vm.title = 'Role Update';
        }

        init();

        function init() {
            roleService.getRole(vm.roleId).then(function (data) {
                vm.role = data.result;
            },
                function (errorMessage) {
                });
        };

        function Save() {
            if (vm.roleId !== 0) {
                UpdateRole();
            } else {
                InsertRole();
            }
        }

        function InsertRole() {
            roleService.saveRole(vm.role).then(function (data) {
                Close();
            },
                function (errorMessage) {
                });
        }

        function UpdateRole() {
            roleService.updateRole(vm.roleId, vm.role).then(function (data) {
                Close();
            },
                function (errorMessage) {
                });
        }

        function Close() {
            var url = location.url('/roles');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }
    }
})();
