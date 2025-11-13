

(function () {

    'use strict';

    var controllerId = 'freedomFighterAddController';

    angular.module('app').controller(controllerId, freedomFighterAddController);
    freedomFighterAddController.$inject = ['$routeParams', 'freedomFighterService', 'notificationService', '$location'];

    function freedomFighterAddController(routeParams, freedomFighterService, notificationService, location) {
        var vm = this;
        vm.freedomFighterId =0;
        vm.title = 'Freedom Fighter Add';
        vm.freedomFighter = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.freedomFighterForm = {};

        if (routeParams.freedomFighterId !== undefined && routeParams.freedomFighterId !== '') {
            vm.freedomFighterId = routeParams.freedomFighterId;
          vm.saveButtonText = 'Update';
          vm.title = 'Freedom Fighter Update';
        }

        Init();
        function Init() {
            freedomFighterService.getFreedomFighter(vm.freedomFighterId).then(function (data) {
                vm.freedomFighter = data.result;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

		function save() {
			
            if (vm.freedomFighterId !== 0 && vm.freedomFighterId !=='') {
                updateFreedomFighter();
			} else {
                insertFreedomFighter();
            }
        }

        function insertFreedomFighter() {

            freedomFighterService.saveFreedomFighter(vm.freedomFighter).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
        function updateFreedomFighter() {
            freedomFighterService.updateFreedomFighter(vm.freedomFighterId, vm.freedomFighter).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/freedom-fighters";
            location.path(url);
        }

    }
})();
