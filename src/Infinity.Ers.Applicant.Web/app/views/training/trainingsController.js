(function () {

    'use strict';
    var controllerId = 'trainingsController';
    angular.module('app').controller(controllerId, trainingsController);
    trainingsController.$inject = ['$routeParams', 'trainingService', 'notificationService', '$location'];

    function trainingsController($routeParams, trainingService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.trainings = [];
        vm.addTraining = addTraining;
        vm.updateTraining = updateTraining;
        vm.deleteTraining = deleteTraining;
    
        init();
        function init() {
            trainingService.getTrainings().then(function (data) {
                vm.trainings = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addTraining() {
            var url = "/training-create";
            location.path(url);
        }

        function updateTraining(training) {
            var url = location.url('/training-modify/' + training.trainingId);
            location.path(url.$$url);
        }

        function deleteTraining(training) {
            trainingService.deleteTraining(training.trainingId).then(function (data) {
                init();
            });
        }

    }

})();
