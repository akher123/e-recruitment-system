(function () {
    'use strict';
    var controllerId = 'subjectAddController';
    angular.module('app').controller(controllerId, subjectAddController);
    subjectAddController.$inject = ['$routeParams', 'subjectService', 'notificationService', '$location'];

    function subjectAddController(routeParams, subjectService, notificationService, location) {
        var vm = this;
        vm.subjectId = 0;
        vm.examCategoryId = 0;
        vm.title = 'Subject Add';
        vm.subject = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.subjectForm = {};

        if (routeParams.subjectId !== undefined && routeParams.subjectId !== '') {
            vm.subjectId = routeParams.subjectId;
            vm.saveButtonText = 'Update';
            vm.title = 'Subject Update';
        }

        Init();
        function Init() {
            subjectService.getSubject(vm.subjectId).then(function (data) {
                vm.subject = data.result.subject;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.subjectId > 0) {
                updateSubject();
            } else {
                insertSubject();
            }
        }

        function insertSubject() {
            subjectService.saveSubject(vm.subject).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateSubject() {
            subjectService.updateSubject(vm.subjectId, vm.subject).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
      
        function close() {
            var url = "/subjects";
            location.path(url);
        }
    }
})();
