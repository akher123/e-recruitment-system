(function () {

	'use strict';

	var controllerId = 'basicSeatPlansController';
	angular.module('app').controller(controllerId, basicSeatPlansController);
	basicSeatPlansController.$inject = ['$routeParams', 'basicSeatPlanService', 'downloadService', 'notificationService', '$location'];

	function basicSeatPlansController($routeParams, basicSeatPlanService, downloadService, notificationService, location) {
		/* jshint validthis:true */
		var vm = this;
		vm.basicSeatPlans = [];
		vm.addBasicSeatPlan = addBasicSeatPlan;
		vm.updateBasicSeatPlan = updateBasicSeatPlan;
		vm.deleteBasicSeatPlan = deleteBasicSeatPlan;
		vm.getSeatPlanDetails = getSeatPlanDetails;
        vm.downloadSeatPlanDetails = downloadSeatPlanDetails;
       

		init();
		function init() {
			basicSeatPlanService.getBasicSeatPlans().then(function (data) {
				vm.basicSeatPlans = data.result;
			},
				function (errorMessage) {
					notificationService.displayError(errorMessage.message);
				});
		}

		function addBasicSeatPlan() {
			var url = '/basic-seat-plan-create';
			location.path(url);
		}

		function updateBasicSeatPlan(basicSeatPlan) {
			var url = location.url('/basic-seat-plan-modify/' + basicSeatPlan.basicSeatPlanId);
			location.path(url.$$url);
		}

		function deleteBasicSeatPlan(basicSeatPlan) {
			basicSeatPlanService.deleteBasicSeatPlan(basicSeatPlan.basicSeatPlanId).then(function (data) {
				init();
			});
		}

		function getSeatPlanDetails(basicSeatPlan) {
			var url = location.url('/seat-plan-details/' + basicSeatPlan.basicSeatPlanId);
			location.path(url.$$url);
		}

		function downloadSeatPlanDetails(basicSeatPlan) {
			var url = basicSeatPlanService.downloadSeatPlanDetails(basicSeatPlan.basicSeatPlanId);
			downloadService.downloadFile(url);
		}
	}

})();
