(function () {
    'use strict';
    var controllerId = 'examinationAddController';
    angular.module('app').controller(controllerId, examinationAddController);
    examinationAddController.$inject = ['$routeParams', 'examinationService', 'notificationService', '$location'];

    function examinationAddController(routeParams, examinationService, notificationService, location) {
        var vm = this;
        vm.examinationId = 0;
        vm.title = 'Examination Add';
        vm.examination = {};
        vm.examCategories = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.examinationForm = {};

        if (routeParams.examinationId !== undefined && routeParams.examinationId !== '') {
            vm.examinationId = routeParams.examinationId;
            vm.saveButtonText = 'Update';
            vm.title = 'Examination Update';
        }

        Init();
        function Init() {
            examinationService.getExamination(vm.examinationId).then(function (data) {
                vm.examination = data.result.examination;
                vm.examCategories = data.result.examCategories;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.examinationId !== 0) {
                updateExamination();
            } else {
                insertExamination();
            }
        }

        function insertExamination() {
            examinationService.saveExamination(vm.examination).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateExamination() {
            examinationService.updateExamination(vm.examinationId, vm.examination).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/examinations";
            location.path(url);
        }

    }
})();
