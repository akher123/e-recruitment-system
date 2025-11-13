(function () {
	'use strict';
	var controllerId = 'examCategoriesController';
	angular.module('app').controller(controllerId, examCategoriesController);
	examCategoriesController.$inject = ['$routeParams', 'examCategoryService', 'notificationService', '$location'];
	function examCategoriesController($routeParams, examCategoryService, notificationService, location) {
		/* jshint validthis:true */
		var vm = this;
		vm.examCategories = [];
		vm.addExamCategory = addExamCategory;
		vm.updateExamCategory = updateExamCategory;
		vm.deleteExamCategory = deleteExamCategory;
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
			examCategoryService.getExamCategories(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
				vm.examCategories = data.result;
				vm.total = data.total;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addExamCategory() {
			var url = "/exam-category-create";
			location.path(url);
		}

		function updateExamCategory(examCategory) {
			var url = location.url('/exam-category-modify/' + examCategory.examCategoryId);
			location.path(url.$$url);
		}

		function deleteExamCategory(examCategory) {
			examCategoryService.deleteExamCategory(examCategory.examCategoryId).then(function (data) {
				init();
			});
		}

		function pageChanged() {
			var url = location.url('/exam-categories');
			location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
		}

		function onSearch() {
			vm.pageNumber = 1;
			pageChanged();
		}
	}

})();
