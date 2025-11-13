

(function () {

    'use strict';

	var controllerId = 'bloodGroupAddController';

	angular.module('app').controller(controllerId, bloodGroupAddController);
	bloodGroupAddController.$inject = ['$routeParams', 'bloodGroupService', 'notificationService', '$location'];

	function bloodGroupAddController(routeParams, bloodGroupService, notificationService, location) {
        var vm = this;
        vm.bloodGroupId =0;
        vm.title = 'Blood Group Add';
        vm.bloodGroup = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
		vm.bloodGroupForm = {};

		if (routeParams.bloodGroupId !== undefined && routeParams.bloodGroupId !== '') {
			vm.bloodGroupId = routeParams.bloodGroupId;
          vm.saveButtonText = 'Update';
          vm.title = 'Blood Group Update';
        }

        Init();
        function Init() {
			bloodGroupService.getBloodGroup(vm.bloodGroupId).then(function (data) {
				vm.bloodGroup = data.result;
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

		function save() {
			
			if (vm.bloodGroupId !== 0 && vm.bloodGroupId !=='') {
                updateBloodGroup();
			} else {
				insertBloodGroup();
            }
        }

		function insertBloodGroup() {

			bloodGroupService.saveBloodGroup(vm.bloodGroup).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }
		function updateBloodGroup() {
			bloodGroupService.updateBloodGroup(vm.bloodGroupId, vm.bloodGroup).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/blood-groups";
            location.path(url);
        }

    }
})();
