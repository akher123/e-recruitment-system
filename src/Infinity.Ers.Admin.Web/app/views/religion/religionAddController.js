

(function () {

    'use strict';

	var controllerId = 'religionAddController';

	angular.module('app').controller(controllerId, religionAddController);
	religionAddController.$inject = ['$routeParams', 'religionService', 'notificationService', '$location'];

	function religionAddController(routeParams, religionService, notificationService, location) {
        var vm = this;
		vm.religionId =0;
		vm.title = 'Religion Add';
		vm.religion = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
		vm.religionForm = {};

		if (routeParams.religionId !== undefined && routeParams.religionId !== '') {
			vm.religionId = routeParams.religionId;
          vm.saveButtonText = 'Update';
		  vm.title = 'Religion Update';
        }

        Init();
        function Init() {
			religionService.getReligion(vm.religionId).then(function (data) {
				vm.religion = data.result;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

		function save() {
			
			if (vm.religionId !== 0 && vm.religionId !=='') {
				updateReligion();
			} else {
				insertReligion();
            }
        }

		function insertReligion() {

			religionService.saveReligion(vm.religion).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
		function updateReligion() {
			religionService.updateReligion(vm.religionId, vm.religion).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
			var url = "/religions";
            location.path(url);
        }

    }
})();
