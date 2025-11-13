

(function () {

    'use strict';

    var controllerId = 'districtAddController';

    angular.module('app').controller(controllerId, districtAddController);
    districtAddController.$inject = ['$routeParams', 'districtService', 'notificationService', '$location'];

    function districtAddController(routeParams, districtService, notificationService, location) {
        var vm = this;
        vm.districtId = 0;
        vm.title = 'District Add';
        vm.district = {};
        vm.divissions = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.districtForm = {};

        if (routeParams.districtId !== undefined && routeParams.districtId !== '') {
          vm.districtId = routeParams.districtId;
          vm.saveButtonText = 'Update';
          vm.title = 'District Update';
        }

        Init();
        function Init() {
            districtService.getDistrict(vm.districtId).then(function (data) {
                vm.district = data.result.district;
                vm.divissions = data.result.divissions;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.districtId > 0) {
                updateDistrict();
            } else {
                insertDistrict();
            }
        }

        function insertDistrict() {
            districtService.saveDistrict(vm.district).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateDistrict() {
            districtService.updateDistrict(vm.districtId, vm.district).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/districts";
            location.path(url);
        }

    }
})();
