(function () {

    'use strict';

    var controllerId = 'trainingAddController';

    angular.module('app').controller(controllerId, trainingAddController);
    trainingAddController.$inject = ['$routeParams', 'trainingService', 'notificationService', '$location'];

    function trainingAddController(routeParams, trainingService, notificationService, location) {
        var vm = this;
        vm.years = [];
        vm.durationTypes = [];
        vm.trainingId = 0;
        vm.title = 'Training Add';
        vm.training = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.trainingForm = {};
 
        if (routeParams.trainingId !== undefined && routeParams.trainingId !== '') {
            vm.trainingId = routeParams.trainingId;
            vm.saveButtonText = 'Update';
            vm.title = 'Training Update';
        }

        Init();
        function Init() {
            
            trainingService.getTraining(vm.trainingId).then(function (data) {
                vm.training = data.result.training;
                vm.years = data.result.years;
                vm.durationTypes = data.result.durationTypes;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.trainingId !== 0 && vm.trainingId !== '') {
                updateTraining();
            } else {
                insertTraining();
            }
        }

        function insertTraining() {
            trainingService.saveTraining(vm.training).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateTraining() {
            trainingService.updateTraining(vm.trainingId, vm.training).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/trainings";
            location.path(url);
        }
    }
})();
