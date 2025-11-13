(function () {

    'use strict';
    var controllerId = 'resultAddController';
    angular.module('app').controller(controllerId, resultAddController);
    resultAddController.$inject = ['$routeParams', 'resultService', 'notificationService', '$location'];

    function resultAddController(routeParams, resultService, notificationService, location) {
        var vm = this;
        vm.resultId = 0;
        vm.title = 'Result Add';
        vm.result = {};
        vm.examCategories = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.resultForm = {};

        if (routeParams.resultId !== undefined && routeParams.resultId !== '') {
            vm.resultId = routeParams.resultId;
            vm.saveButtonText = 'Update';
            vm.title = 'Result Update';
        }

        Init();
        function Init() {
            resultService.getResult(vm.resultId).then(function (data) {
                vm.result = data.result.result;
                vm.examCategories = data.result.examCategories;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.resultId !== 0) {
                updateResult();
            } else {
                insertResult();
            }
        }

        function insertResult() {
            resultService.saveResult(vm.result).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateResult() {
            resultService.updateResult(vm.resultId, vm.result).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/results";
            location.path(url);
        }

    }
})();
