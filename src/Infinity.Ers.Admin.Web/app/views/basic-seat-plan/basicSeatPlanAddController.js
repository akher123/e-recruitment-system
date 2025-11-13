(function () {
    'use strict';
    var controllerId = 'basicSeatPlanAddController';

    angular.module('app').controller(controllerId, basicSeatPlanAddController);
    basicSeatPlanAddController.$inject = ['$routeParams', 'basicSeatPlanService', 'notificationService', '$location'];

    function basicSeatPlanAddController(routeParams, basicSeatPlanService, notificationService, location) {
        var vm = this;
        vm.basicSeatPlanId = 0;
        vm.title = 'Seat Plan Add';
        vm.basicSeatPlan = {};
        vm.circulars = [];
        vm.circularDetails = [];
        vm.examTypes = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.basicSeatPlanForm = {};
        vm.GetCircularDetailByCircular = GetCircularDetailByCircular;
        vm.updateBasicSeatPlan = updateBasicSeatPlan;

        if (routeParams.basicSeatPlanId !== undefined && routeParams.basicSeatPlanId !== '') {
            vm.basicSeatPlanId = routeParams.basicSeatPlanId;
            vm.saveButtonText = 'Update';
            vm.title = 'Seat Plan Update';
        }

        Init();
        function Init() {
            basicSeatPlanService.getBasicSeatPlan(vm.basicSeatPlanId).then(function (data) {
                vm.basicSeatPlan = data.result.basicSeatPlan;
                vm.circulars = data.result.circulars;
                vm.circularDetails = data.result.circularDetails;
                vm.examTypes = data.result.examTypes;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.basicSeatPlanId !== 0 && vm.basicSeatPlanId !== '') {
                updateBasicSeatPlan();
            } else {
                insertBasicSeatPlan();
            }
        }

        function insertBasicSeatPlan() {
            basicSeatPlanService.saveBasicSeatPlan(vm.basicSeatPlan).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateBasicSeatPlan() {
            basicSeatPlanService.updateBasicSeatPlan(vm.basicSeatPlanId, vm.basicSeatPlan).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function GetCircularDetailByCircular(circularId) {
            basicSeatPlanService.GetCircularDetailByCircular(circularId).then(function (data) {
                vm.circularDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/basic-seat-plans";
            location.path(url);
        }

    }
})();
