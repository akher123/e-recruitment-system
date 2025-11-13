

(function () {

    'use strict';

    var controllerId = 'serviceFeeAddController';

    angular.module('app').controller(controllerId, serviceFeeAddController);
    serviceFeeAddController.$inject = ['$routeParams', 'serviceFeeService', 'notificationService', '$location'];

    function serviceFeeAddController(routeParams, serviceFeeService, notificationService, location) {
        var vm = this;
        vm.serviceFeeId = 0;
        vm.title = 'Service Fee Add';
        vm.serviceFee = {};
        vm.periods = [{ text: '2 Year', value: 2 }, { text: '3 Year', value: 3 },{text:'Life Time',value:5}];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.serviceFeeForm = {};

        if (routeParams.serviceFeeId !== undefined && routeParams.serviceFeeId !== '') {
            vm.serviceFeeId = routeParams.serviceFeeId;
           vm.saveButtonText = 'Update';
          vm.title = 'Service Fee Update';
        }

        Init();
        function Init() {
            serviceFeeService.getServiceFee(vm.serviceFeeId).then(function (data) {
                vm.serviceFee = data.result;
               // vm.periods = data.result.periods;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.serviceFeeId > 0) {
                updateServiceFee();
            } else {
                insertServiceFee();
            }
        }

        function insertServiceFee() {
            serviceFeeService.saveServiceFee(vm.serviceFee).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateServiceFee() {
            serviceFeeService.updateServiceFee(vm.serviceFeeId, vm.serviceFee).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/service-fees";
            location.path(url);
        }

    }
})();
