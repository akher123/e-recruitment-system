(function () {

	'use strict';

	var controllerId = 'religionsController';
	angular.module('app').controller(controllerId, religionsController);
	religionsController.$inject = ['$routeParams', 'religionService', 'notificationService', '$location'];

	function religionsController($routeParams, religionService, notificationService, location) {

		/* jshint validthis:true */
		var vm = this;
		vm.religions = [];
		vm.addReligion = addReligion;
		vm.updateReligion = updateReligion;
		vm.deleteReligion = deleteReligion;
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
			religionService.getReligions(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
				vm.religions = data.result;
				vm.total = data.total;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addReligion() {
			var url = "/religion-create";
			location.path(url);
		}

		function updateReligion(religion) {
			var url = location.url('/religion-modify/' + religion.religionId);
			location.path(url.$$url);
		}

		function deleteReligion(religion) {
			religionService.deleteReligion(religion.religionId).then(function (data) {
				init();
			});
		}

		function pageChanged() {
			var url = location.url('/religions');
			location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
		}

		function onSearch() {
			vm.pageNumber = 1;
			pageChanged();
		}
	}

})();
