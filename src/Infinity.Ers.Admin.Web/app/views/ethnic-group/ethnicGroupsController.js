(function () {

	'use strict';

	var controllerId = 'ethnicGroupsController';
	angular.module('app').controller(controllerId, ethnicGroupsController);
	ethnicGroupsController.$inject = ['$routeParams', 'ethnicGroupService', 'notificationService', '$location'];

	function ethnicGroupsController($routeParams, ethnicGroupService, notificationService, location) {

		/* jshint validthis:true */
		var vm = this;
		vm.ethnicGroups = [];
		vm.addEthnicGroup = addEthnicGroup;
		vm.updateEthnicGroup = updateEthnicGroup;
		vm.deleteEthnicGroup = deleteEthnicGroup;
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
			ethnicGroupService.getEthnicGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
				vm.ethnicGroups = data.result;
				vm.total = data.total;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addEthnicGroup() {
			var url = "/ethnic-group-create";
			location.path(url);
		}

		function updateEthnicGroup(ethnicGroup) {
			var url = location.url('/ethnic-group-modify/' + ethnicGroup.ethnicGroupId);
			location.path(url.$$url);
		}

		function deleteEthnicGroup(ethnicGroup) {
			ethnicGroupService.deleteEthnicGroup(ethnicGroup.ethnicGroupId).then(function (data) {
				init();
			});
		}

		function pageChanged() {
			var url = location.url('/ethnic-groups');
			location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
		}

		function onSearch() {
			vm.pageNumber = 1;
			pageChanged();
		}
	}

})();
