(function () {

    'use strict';

    var controllerId = 'RolesController';

    angular.module('app').controller(controllerId, rolesController);

    rolesController.$inject = ['$routeParams', 'roleService', '$location', 'notificationService'];

    function rolesController(routeParams, roleService, location, notificationService) {

        /* jshint validthis:true */
        var vm = this;

        vm.roles = {};
        vm.addRole = addRole;
        vm.deleteRole = deleteRole;
        vm.updateRole = updateRole;
        vm.addRoleFeatures = addRoleFeatures;
        vm.searchText = '';
        vm.searchRole = searchRole;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        vm.pageChanged = pageChanged;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }

        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }

        init();

        function init() {
            roleService.getRoles(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.roles = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage);
                });
        }

        function addRole() {
            var url = "/role-create";
            location.path(url);
        }
        function addRoleFeatures(role) {
            var url = location.url("/role-features/" + role.id);
        
            location.path(url.$$url);
           
        }

        function updateRole(role) {
            var url = location.url("/role-modify/" + role.id);
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function deleteRole(role) {
            roleService.deleteRole(role.id).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/roles');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function searchRole() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }
})();