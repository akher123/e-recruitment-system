(function () {

    'use strict';

    var controllerId = 'examInstituteAddController';

    angular.module('app').controller(controllerId, examInstituteAddController);
    examInstituteAddController.$inject = ['$routeParams', 'examInstituteService', 'notificationService', '$location'];

    function examInstituteAddController(routeParams, examInstituteService, notificationService, location) {
        var vm = this;
        vm.years = [];
       // vm.examInstitutes = [];
        vm.examInstituteId = 0;
        vm.title = 'Examination Institute Add';
        vm.examInstitute = {};
        vm.divisions = [];
        vm.upazilas = [];
        vm.divisionId = 0;
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.examInstituteForm = {};
        vm.getDistrictByDivission = getDistrictByDivission;
        vm.getUpazilaByDistrict = getUpazilaByDistrict;
 
        if (routeParams.examInstituteId !== undefined && routeParams.examInstituteId !== '') {
            vm.examInstituteId = routeParams.examInstituteId;
            vm.saveButtonText = 'Update';
            vm.title = 'Examination Institute Update';
        }

        Init();
        function Init() {
            examInstituteService.getExamInstitute(vm.examInstituteId).then(function (data) {
                vm.examInstitute = data.result.examInstitute;
                vm.divisions = data.result.divisions;
                vm.districts = data.result.districts;
                vm.upazilas = data.result.upazilas;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.examInstituteId !== 0 && vm.examInstituteId !== '') {
                updateExamInstitute();
            } else {
                insertExamInstitute();
            }
        }

        function insertExamInstitute() {
            examInstituteService.saveExamInstitute(vm.examInstitute).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateExamInstitute() {
            examInstituteService.updateExamInstitute(vm.examInstituteId, vm.examInstitute).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function getDistrictByDivission(divisionId) {
            examInstituteService.getDistrictsByDivission(divisionId).then(function (data) {
                vm.districts = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getUpazilaByDistrict(districtId) {
            examInstituteService.getUpazilasByDistrict(districtId).then(function (data) {
                vm.upazilas = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/exam-institutes";
            location.path(url);
        }
    }
})();
