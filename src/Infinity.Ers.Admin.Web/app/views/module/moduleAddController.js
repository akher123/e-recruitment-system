

(function () {

    'use strict';

    var controllerId = 'moduleAddController';

    angular.module('app').controller(controllerId, moduleAddController);
    moduleAddController.$inject = ['$routeParams', 'moduleService', 'notificationService', '$location'];

    function moduleAddController(routeParams, moduleService, notificationService, location) {
        var vm = this;
        vm.moduleId = 0;
        vm.title = 'Module Add';
        vm.module = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.moduleForm = {};

        if (routeParams.moduleId !== undefined && routeParams.moduleId !== '') {
            vm.moduleId = routeParams.moduleId;
            vm.saveButtonText = 'Update';
            vm.title = 'Module Update';
        }

        Init();
        function Init() {
            moduleService.getModule(vm.moduleId).then(function (data) {
              vm.module = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.moduleId !== 0) {
                updateModule();
            } else {
                insertModule();
            }
        }

        function insertModule() {
            moduleService.saveModule(vm.module).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateModule() {
    
          moduleService.updateModule(vm.moduleId, vm.module ).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/modules";
            location.path(url);
        }

    }
})();
