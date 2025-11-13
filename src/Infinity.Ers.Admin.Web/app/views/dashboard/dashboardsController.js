(function () {

    'use strict';
    var controllerId = 'dashboardsController';
    angular.module('app').controller(controllerId, dashboardsController);
    dashboardsController.$inject = ['$routeParams', 'dashboardService', 'notificationService', '$location'];

    function dashboardsController($routeParams, dashboardService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.circularId = 0;
        vm.totalRegisteredApplicants = 0;
        vm.cadreCirculars = [];
        vm.nonCadreCirculars = [];
        vm.notification = {};
        vm.getCadreCircularDetails = getCadreCircularDetails;
        vm.getNonCadreCircularDetails = getNonCadreCircularDetails;

        init();
        function init() {
            dashboardService.getDashboardData().then(function (data) {
                vm.cadreCirculars = data.result.cadreCirculars;
                vm.nonCadreCirculars = data.result.nonCadreCirculars;
                vm.totalRegisteredApplicants = data.result.totalRegisteredApplicants["totalRegisterApplicants"];
                vm.notification = data.result.notification;
               
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function getCadreCircularDetails(circularId) {
            var url = location.url('/get-cadre-circular-detail-information/' + circularId);
            location.path(url.$$url);
        }
        function getNonCadreCircularDetails(circularId) {
            var url = location.url('/get-non-cadre-circular-detail-information/' + circularId);
            location.path(url.$$url);
        }

    }

})();
