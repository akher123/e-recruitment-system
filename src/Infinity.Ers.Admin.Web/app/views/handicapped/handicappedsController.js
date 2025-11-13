(function () {

	'use strict';

	var controllerId = 'handicappedsController';
	angular.module('app').controller(controllerId, handicappedsController);
	handicappedsController.$inject = ['$routeParams', 'handicappedService', 'notificationService', '$location'];

	function handicappedsController($routeParams, handicappedService, notificationService, location) {

		/* jshint validthis:true */
		var vm = this;
		vm.handicappeds = [];
		vm.addHandicapped = addHandicapped;
		vm.updateHandicapped = updateHandicapped;
		vm.deleteHandicapped = deleteHandicapped;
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
			handicappedService.getHandicappeds(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
				vm.handicappeds = data.result;
				vm.total = data.total;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addHandicapped() {
			var url = "/handicapped-create";
			location.path(url);
		}

		function updateHandicapped(handicapped) {
			var url = location.url('/handicapped-modify/' + handicapped.handicappedId);
			location.path(url.$$url);
		}

		function deleteHandicapped(handicapped) {
			handicappedService.deleteHandicapped(handicapped.handicappedId).then(function (data) {
				init();
			});
		}

		function pageChanged() {
			var url = location.url('/handicappeds');
			location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
		}

		function onSearch() {
			vm.pageNumber = 1;
			pageChanged();
		}
	}

})();
