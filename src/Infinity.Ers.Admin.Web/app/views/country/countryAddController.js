

(function () {

    'use strict';

    var controllerId = 'countryAddController';

    angular.module('app').controller(controllerId, countryAddController);
    countryAddController.$inject = ['$routeParams', 'countryService', 'notificationService', '$location'];

    function countryAddController(routeParams, countryService, notificationService, location) {
        var vm = this;
        vm.countryId = 0;
        vm.title = 'Country Add';
        vm.country = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.countryForm = {};

        if (routeParams.countryId !== undefined && routeParams.countryId !== '') {
            vm.countryId = routeParams.countryId;
            vm.saveButtonText = 'Update';
            vm.title = 'Country Update';
        }

        Init();
        function Init() {
            countryService.getCountry(vm.countryId).then(function (data) {
                vm.country = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.countryId !== 0) {
                updateCountry();
            } else {
                insertCountry();
            }
        }

        function insertCountry() {
            countryService.saveCountry(vm.country).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateCountry() {
            countryService.updateCountry(vm.countryId, vm.country).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/countrys";
            location.path(url);
        }

    }
})();
