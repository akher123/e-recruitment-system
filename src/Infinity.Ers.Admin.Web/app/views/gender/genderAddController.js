(function () {

    'use strict';

    var controllerId = 'genderAddController';

    angular.module('app').controller(controllerId, genderAddController);
    genderAddController.$inject = ['$routeParams', 'genderService', 'notificationService', '$location'];

    function genderAddController(routeParams, genderService, notificationService, location) {
        var vm = this;
        vm.genderId = 0;
        vm.title = 'Gender Add';
        vm.gerder = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.gerderForm = {};

        if (routeParams.genderId !== undefined && routeParams.genderId !== '') {
            vm.genderId = routeParams.genderId;
            vm.saveButtonText = 'Update';
            vm.title = 'Gender Update';
        }

        Init();
        function Init() {
            genderService.getGender(vm.genderId).then(function (data) {
                vm.gender = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.genderId !== 0 && vm.genderId !== '') {
                updateGender();
            } else {
                insertGender();
            }
        }

        function insertGender() {
            genderService.saveGender(vm.gender).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateGender() {
            genderService.updateGender(vm.genderId, vm.gender).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/genders";
            location.path(url);
        }

    }
})();
