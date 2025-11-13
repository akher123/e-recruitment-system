(function () {
    'use strict';
    var controllerId = 'nonCadreApplicationPaymentsController';
    angular.module('app').controller(controllerId, nonCadreApplicationPaymentsController);
    nonCadreApplicationPaymentsController.$inject = ['$routeParams', '$rootScope','dashboardService' ,'paymentService', 'notificationService', '$location'];

    function nonCadreApplicationPaymentsController($routeParams, $rootScope, dashboardService,paymentService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.nonCadrePaymentData = [];
        vm.unpaidNonCadreApplicaitonByApplicationId = {};
        vm.paymentProviders = [];
        vm.applicationId = 0;
        vm.paymentForm = {};
        vm.applicationStore = {};
        vm.save = save;
        if ($routeParams.applicationId !== undefined && $routeParams.applicationId !== '') {
            vm.applicationId = $routeParams.applicationId;
        }
        init();
        function init() {
            paymentService.GetNonCadrePaymentUI(vm.applicationId).then(function (data) {
                vm.nonCadrePaymentData = data.result.nonCadrePaymentData;
                vm.paymentProviders = data.result.paymentProviderSelectModels;
                vm.unpaidNonCadreApplicaitonByApplicationId = data.result.unpaidNonCadreApplicaitonByApplicationId;
                vm.applicationStore.applicationId = vm.unpaidNonCadreApplicaitonByApplicationId.applicationId;
                vm.applicationStore.circularDetailId = vm.unpaidNonCadreApplicaitonByApplicationId.circularDetailId;
                vm.applicationStore.fees = vm.unpaidNonCadreApplicaitonByApplicationId.fees;

            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function save() {
            paymentService.SaveNonCadrePayment(vm.applicationStore).then(function (data) {
                dashboardService.getDashboardData().then(function (data) {
                    $rootScope.applicantDashboard = data.result;

                    notificationService.displaySuccess('Payment successfully completed.');
                })
                gotoAdmitDownload();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function  gotoAdmitDownload(){
            var url = "/non-cadre-admit-card";
            location.path(url);
        }
    }
})();
