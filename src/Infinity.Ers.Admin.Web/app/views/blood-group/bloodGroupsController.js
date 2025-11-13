(function () {

	'use strict';

	var controllerId = 'bloodGroupsController';
	angular.module('app').controller(controllerId, bloodGroupsController);
	bloodGroupsController.$inject = ['$routeParams', 'bloodGroupService', 'notificationService', '$location'];

	function bloodGroupsController($routeParams, bloodGroupService, notificationService, location) {

		/* jshint validthis:true */
		var vm = this;
		vm.bloodGroups = [];
		vm.addBloodGroup = addBloodGroup;
		vm.updateBloodGroup = updateBloodGroup;
		vm.deleteBloodGroup = deleteBloodGroup;
		vm.pageChanged = pageChanged;
		vm.searchText = "";
		vm.onSearch = onSearch;
		vm.pageSize = 10;
		vm.pageNumber = 1;
		vm.total = 0;

		if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
			vm.pageSize = location.search().ps;
		}

		if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
			vm.pageNumber = location.search().pn;
		}
		if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
			vm.searchText = location.search().q;
		}
		init();
		function init() {
			bloodGroupService.getBloodGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
				vm.bloodGroups = data.result;
				vm.total = data.total;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addBloodGroup() {
			var url = "/blood-group-create";
			location.path(url);
		}

		function updateBloodGroup(bloodGroup) {
			var url = location.url('/blood-group-modify/' + bloodGroup.bloodGroupId);
			location.path(url.$$url);
		}

		function deleteBloodGroup(bloodGroup) {
			bloodGroupService.deleteBloodGroup(bloodGroup.bloodGroupId).then(function (data) {
				init();
			});
		}

		function pageChanged() {
			var url = location.url('/blood-groups');
			location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
		}

		function onSearch() {
			vm.pageNumber = 1;
			pageChanged();
		}
	}

})();
