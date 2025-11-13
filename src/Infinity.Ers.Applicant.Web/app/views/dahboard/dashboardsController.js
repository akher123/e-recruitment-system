(function () {
    'use strict';
    var controllerId = 'dashboardsController';
    angular.module('app').controller(controllerId, dashboardsController);
    dashboardsController.$inject = ['$routeParams', 'dashboardService', 'notificationService', '$location'];

    function dashboardsController($routeParams, dashboardService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.applicantDashboard = {};
        init();
        function init() {
            dashboardService.getDashboardData().then(function (data) {
                vm.applicantDashboard = data.result;
              //  console.log("Applicant Dashboard data:" + vm.applicantDashboard.total);
                
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }

})();
