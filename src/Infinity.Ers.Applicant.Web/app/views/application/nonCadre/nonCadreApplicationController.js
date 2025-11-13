(function () {
    'use strict';
    var controllerId = 'nonCadreApplicationController';
    angular.module('app').controller(controllerId, nonCadreApplicationController);
    nonCadreApplicationController.$inject = ['$routeParams', '$rootScope','dashboardService', 'applicationService', 'notificationService', '$location'];

    function nonCadreApplicationController($routeParams, $rootScope, dashboardService, applicationService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.application = {};
        vm.cadreTypeId = 2;
        vm.examinationCenters = [];
        vm.circularDetailId = 0;
        vm.postDetail = {};
        vm.nonCadreApplicationForm = {};
        vm.save = save;

        if ($routeParams.circularDetailId !== undefined && $routeParams.circularDetailId !== '') {
            vm.circularDetailId = $routeParams.circularDetailId;
        }
        init();
        function init() {
            applicationService.getNonCadreApplicationForm(vm.circularDetailId).then(function (data) {
                vm.examinationCenters = data.result.examinationCenters;
                vm.postDetail = data.result.postDetail;
                vm.application = data.result.application;
                vm.application.cadreTypeId = 2;
                vm.application.circularId = vm.postDetail.circularId;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });

        }

        function save() {
            console.log(vm.application);
            applicationService.saveNonCadreApplication(vm.application).then(function (data) {
                dashboardService.getDashboardData().then(function (data) {
                    $rootScope.applicantDashboard = data.result;

                })
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function close(circularId) {
            var url = '/non-cadre-application-list';
            location.path(url);
        }
    }
})();
