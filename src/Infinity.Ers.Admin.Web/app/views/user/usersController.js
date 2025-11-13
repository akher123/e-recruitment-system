(function () {

    'use strict';

    var controllerId = 'UsersController';

    angular.module('app').controller(controllerId, usersController);

    usersController.$inject = ['$routeParams', 'userService', '$location', 'notificationService'];

    function usersController(routeParams, userService, location, notificationService) {

        /* jshint validthis:true */
        var vm = this;

        vm.users =[];
        vm.addUser = addUser;
        vm.deleteUser = deleteUser;
        vm.updateUser = updateUser;
        vm.addUserRoles = addUserRoles,
        vm.searchText = '';
        vm.searchRole = searchRole;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        vm.loginUserId = '';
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
            userService.getUsers(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                    vm.users = data.result.users;
                    vm.total = data.total;
                    vm.loginUserId = data.result.loginUserId;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage);
                });
        }

        function addUser() {
            var url = "/user-create";
            location.path(url);
        }

        function addUserRoles(user) {
            var url = location.url("/user-roles/" + user.id);
            location.path(url.$$url);
        }
        
        function updateUser(user) {
          var url = location.url("/user-modify/" + user.id);
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function deleteUser(user) {
          userService.deleteUser(user.id).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/users');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function searchRole() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }
})();