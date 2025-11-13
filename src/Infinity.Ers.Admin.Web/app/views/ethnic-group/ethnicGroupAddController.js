(function () {

	'use strict';

	var controllerId = 'ethnicGroupAddController';

	angular.module('app').controller(controllerId, ethnicGroupAddController);
	ethnicGroupAddController.$inject = ['$routeParams', 'ethnicGroupService', 'notificationService', '$location'];

	function ethnicGroupAddController(routeParams, ethnicGroupService, notificationService, location) {
		var vm = this;
		vm.ethnicGroupId = 0;
		vm.title = 'Ethnic Group Add';
		vm.ethnicGroup = {};
		vm.saveButtonText = 'Save';
		vm.save = save;
		vm.close = close;
		vm.ethnicGroupForm = {};

		if (routeParams.ethnicGroupId !== undefined && routeParams.ethnicGroupId !== '') {
			vm.ethnicGroupId = routeParams.ethnicGroupId;
			vm.saveButtonText = 'Update';
			vm.title = 'Ethnic Group Update';
		}

		Init();
		function Init() {
			ethnicGroupService.getEthnicGroup(vm.ethnicGroupId).then(function (data) {
				vm.ethnicGroup = data.result;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		};

		function save() {

			if (vm.ethnicGroupId !== 0 && vm.ethnicGroupId !== '') {
				updateEthnicGroup();
			} else {
				insertEthnicGroup();
			}
		}

		function insertEthnicGroup() {

			ethnicGroupService.saveEthnicGroup(vm.ethnicGroup).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}
		function updateEthnicGroup() {
			ethnicGroupService.updateEthnicGroup(vm.ethnicGroupId, vm.ethnicGroup).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function close() {
			var url = "/ethnic-groups";
			location.path(url);
		}

	}
})();
