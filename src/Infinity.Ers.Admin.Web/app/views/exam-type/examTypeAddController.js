

(function () {

    'use strict';

    var controllerId = 'examTypeAddController';

    angular.module('app').controller(controllerId, examTypeAddController);
    examTypeAddController.$inject = ['$routeParams', 'examTypeService', 'notificationService', '$location'];

    function examTypeAddController(routeParams, examTypeService, notificationService, location) {
        var vm = this;
        vm.examTypeId =0;
        vm.title = 'Exam Type Add';
        vm.examType = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.examTypeTypeForm = {};

        if (routeParams.examTypeId !== undefined && routeParams.examTypeId !== '') {
            vm.examTypeId = routeParams.examTypeId;
          vm.saveButtonText = 'Update';
          vm.title = 'Exam Type Update';
        }

        Init();
        function Init() {
            examTypeService.getExamType(vm.examTypeId).then(function (data) {
                vm.examType = data.result;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.examTypeId !==0 && vm.examTypeId!=='') {
                updateExamType();
            } else {
                insertExamType();
            }
        }

        function insertExamType() {
            examTypeService.saveExamType(vm.examType).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateExamType() {
            examTypeService.updateExamType(vm.examTypeId, vm.examType).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/exam-types";
            location.path(url);
        }

    }
})();
