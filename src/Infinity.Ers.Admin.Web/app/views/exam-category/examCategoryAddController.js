(function () {

	'use strict';

	var controllerId = 'examCategoryAddController';

	angular.module('app').controller(controllerId, examCategoryAddController);
	examCategoryAddController.$inject = ['$routeParams', 'examCategoryService', 'notificationService', '$location'];

	function examCategoryAddController(routeParams, examCategoryService, notificationService, location) {
		var vm = this;
		vm.examCategoryId = 0;
		vm.title = 'Exam Category Add';
        vm.examCategory = {};
        vm.boardTypes = [{ text: "Board", value: 1 }, { text: "University", value: 2 }]
		vm.saveButtonText = 'Save';
		vm.save = save;
		vm.close = close;
		vm.examCategoryForm = {};

		if (routeParams.examCategoryId !== undefined && routeParams.examCategoryId !== '') {
			vm.examCategoryId = routeParams.examCategoryId;
			vm.saveButtonText = 'Update';
			vm.title = 'Exam Category Update';
		}

		Init();
		function Init() {
			examCategoryService.getExamCategory(vm.examCategoryId).then(function (data) {
				vm.examCategory = data.result;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		};

		function save() {

			if (vm.examCategoryId !== 0 && vm.examCategoryId !== '') {
				updateExamCategory();
			} else {
				insertExamCategory();
			}
		}

		function insertExamCategory() {
			examCategoryService.saveExamCategory(vm.examCategory).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}
		function updateExamCategory() {
			examCategoryService.updateExamCategory(vm.examCategoryId, vm.examCategory).then(function (data) {
				close();
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function close() {
			var url = "/exam-categories";
			location.path(url);
		}

	}
})();
