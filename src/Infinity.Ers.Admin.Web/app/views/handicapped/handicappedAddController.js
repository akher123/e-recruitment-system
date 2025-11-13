(function () {

	'use strict';

	var controllerId = 'handicappedAddController';

	angular.module('app').controller(controllerId, handicappedAddController);
	handicappedAddController.$inject = ['$routeParams', 'handicappedService', 'notificationService', '$location'];

	function handicappedAddController(routeParams, handicappedService, notificationService, location) {
		var vm = this;
		vm.handicappedId = 0;
		vm.title = 'Handicapped Add';
		vm.handicapped = {};
		vm.saveButtonText = 'Save';
		vm.save = save;
		vm.close = close;
		vm.handicappedForm = {};

		if (routeParams.handicappedId !== undefined && routeParams.handicappedId !== '') {
			vm.handicappedId = routeParams.handicappedId;
			vm.saveButtonText = 'Update';
			vm.title = 'Handicapped Update';
		}

		Init();
		function Init() {
			handicappedService.getHandicapped(vm.handicappedId).then(function (data) {
				vm.handicapped = data.result;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		};

		function save() {

			if (vm.handicappedId !== 0 && vm.handicappedId !== '') {
				updateHandicapped();
			} else {
				insertHandicapped();
			}
		}

		function insertHandicapped() {
			handicappedService.saveHandicapped(vm.handicapped).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}
		function updateHandicapped() {
			handicappedService.updateHandicapped(vm.handicappedId, vm.handicapped).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function close() {
			var url = "/handicappeds";
			location.path(url);
		}

	}
})();
