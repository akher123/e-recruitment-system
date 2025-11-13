(function () {
    'use strict';
    var controllerId = 'seatPlanDetailAddController';

    angular.module('app').controller(controllerId, seatPlanDetailAddController);
    seatPlanDetailAddController.$inject = ['$routeParams', 'seatPlanDetailService', 'notificationService', '$location'];

    function seatPlanDetailAddController(routeParams, seatPlanDetailService, notificationService, location) {
        var vm = this;
        vm.seatPlanDetailId = 0;
        vm.basicSeatPlanId = 0;
        vm.title = 'Seat Plan Detail Add';
        vm.seatPlanDetail = {};
        vm.divisions = [];
        vm.districts = [];
        vm.upazilas = [];
        vm.examInstitutes = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.seatPlanDetailForm = {};
        vm.basicSeatPlan = {};

        vm.getDistrictByDivission = getDistrictByDivission;
        vm.getUpazilaByDistrict = getUpazilaByDistrict;
        vm.getExamInstitutionByUpazila = getExamInstitutionByUpazila;


        if (routeParams.basicSeatPlanId !== undefined && routeParams.basicSeatPlanId !== '') {
            vm.basicSeatPlanId = routeParams.basicSeatPlanId;
        }
        if (routeParams.seatPlanDetailId !== undefined && routeParams.seatPlanDetailId !== '') {
            vm.seatPlanDetailId = routeParams.seatPlanDetailId;
            vm.saveButtonText = 'Update';
            vm.title = 'Seat Plan Detail Update';
        }

        

        Init();
        function Init() {
            seatPlanDetailService.getSeatPlanDetail(vm.seatPlanDetailId, vm.basicSeatPlanId).then(function (data) {
                vm.seatPlanDetail = data.result.seatPlanDetail;
                vm.basicSeatPlan = data.result.basicSeatPlan;
                vm.divisions = data.result.divisions;
                vm.districts = data.result.districts;
                vm.upazilas = data.result.upazilas;
                vm.examInstitutes = data.result.examInstitutes;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.seatPlanDetailId !== 0 && vm.seatPlanDetailId !== '') {
                updateSeatPlanDetail();
            } else {
                insertSeatPlanDetail();
            }
        }

        function insertSeatPlanDetail() {
            seatPlanDetailService.saveSeatPlanDetail(vm.seatPlanDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateSeatPlanDetail() {
            seatPlanDetailService.updateSeatPlanDetail(vm.seatPlanDetailId, vm.seatPlanDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function GetCircularDetailByCircular(circularId) {
            seatPlanDetailService.GetCircularDetailByCircular(circularId).then(function (data) {
                vm.circularDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getDistrictByDivission(divisionId) {
            seatPlanDetailService.getDistrictsByDivision(divisionId).then(function (data) {
                vm.districts = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getUpazilaByDistrict(districtId) {
            seatPlanDetailService.getUpazilaByDistrict(districtId).then(function (data) {
                vm.upazilas = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getExamInstitutionByUpazila(upazilaId) {
            seatPlanDetailService.getExamInstitutionByUpazila(upazilaId).then(function (data) {
                vm.examInstitutes = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/seat-plan-details/" + vm.basicSeatPlanId;
            location.path(url);
        }

    }
})();
