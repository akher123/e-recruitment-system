(function () {

    'use strict';

    var controllerId = 'UserAddController';

    angular.module('app').controller(controllerId, userAddController);

    userAddController.$inject = ['$routeParams', 'userService', '$location', 'notificationService'];

    function userAddController(routeParams, userService, location, notificationService) {

        var vm = this;
        vm.title = 'User Add';
        vm.user = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.userForm = {};
        vm.userId = '';
        vm.searchText = '';
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.languages = [];

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }

        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }

        if (routeParams.userId !== undefined && routeParams.userId !== '') {
            vm.userId = routeParams.userId;
            vm.saveButtonText = 'Update';
            vm.title = 'User Update';
        }

        init();

        function init() {
            userService.getUser(vm.userId).then(function (data) {
                vm.user = data.result.user;
                vm.languages = data.result.languages
            },
            function (errorMessage) {
                notificationService.displayError(errorMessage.message);
            });
        };

        function save() {
            if (vm.userId !== '' && vm.userId !== null) {
                updateUser();
            } else {
                insertUser();
            }
        }

        function insertUser() {
            userService.saveUser(vm.user).then(function (data) {
                notificationService.displaySuccess("User added successfully");
                close();
            },
              function (errorMessage) {
                  notificationService.displayError(errorMessage.message);
              });
        }

        function updateUser() {
            userService.updateUser(vm.userId, vm.user).then(function (data) {
                notificationService.displaySuccess("User update successfully");
                close();
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = location.url('/users');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }
    }
})();
