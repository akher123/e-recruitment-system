(function () {

    'use strict';

    var controllerId = 'gradeAddController';

    angular.module('app').controller(controllerId, gradeAddController);
    gradeAddController.$inject = ['$routeParams', 'gradeService', 'notificationService', '$location'];

    function gradeAddController(routeParams, gradeService, notificationService, location) {
        var vm = this;
        vm.gradeId = 0;
        vm.title = 'Grade Add';
        vm.grade = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.gradeForm = {};

        if (routeParams.gradeId !== undefined && routeParams.gradeId !== '') {
            vm.gradeId = routeParams.gradeId;
            vm.saveButtonText = 'Update';
            vm.title = 'Grade Update';
        }

        Init();
        function Init() {
            gradeService.getGrade(vm.gradeId).then(function (data) {
                vm.grade = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.gradeId !== 0 && vm.gradeId !== '') {

                updateGrade();
            } else {

                insertGrade();
            }
        }

        function insertGrade() {
            gradeService.saveGrade(vm.grade).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateGrade() {
            gradeService.updateGrade(vm.gradeId, vm.grade).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/grades";
            location.path(url);
        }

    }
})();
