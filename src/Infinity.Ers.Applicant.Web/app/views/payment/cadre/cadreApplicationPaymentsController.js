(function () {
    'use strict';
    var controllerId = 'cadreApplicationPaymentsController';
    angular.module('app').controller(controllerId, cadreApplicationPaymentsController);
    cadreApplicationPaymentsController.$inject = ['$routeParams', '$rootScope','dashboardService', 'paymentService', 'notificationService', '$location'];

    function cadreApplicationPaymentsController($routeParams, $rootScope, dashboardService, paymentService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.cadrePaymentData = [];
        vm.unpaidApplicaitonByApplicationId = {};
        vm.unpaidCadreApplicaitonByApplicationId = {};
        vm.paymentProviders = [];
        vm.applicationId = 0;
        vm.paymentForm = {};
        vm.applicationStore = {};
        vm.save = save;
        //vm.doNonCadreApplicationPayment = doNonCadreApplicationPayment;
        if ($routeParams.applicationId !== undefined && $routeParams.applicationId !== '') {
            vm.applicationId = $routeParams.applicationId;
        }
        init();
        function init() {
            paymentService.GetCadrePaymentUI(vm.applicationId).then(function (data) {
               // console.log(data);
                vm.cadrePaymentData = data.result.nonCadrePaymentData;
                vm.paymentProviders = data.result.paymentProviderSelectModels;
                vm.unpaidCadreApplicaitonByApplicationId = data.result.unpaidCadreApplicaitonByApplicationId;
                vm.applicationStore.applicationId = vm.unpaidCadreApplicaitonByApplicationId.applicationId;
                vm.applicationStore.circularDetailId = vm.unpaidApplicaitonByApplicationId.circularDetailId;
                vm.applicationStore.fees = vm.unpaidCadreApplicaitonByApplicationId.fees;


            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function save() {
            paymentService.SaveCadrePayment(vm.applicationStore).then(function (data) {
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
        function gotoAdmitDownload() {
            var url = "/cadre-admit-card";
            location.path(url);
        }
    }
})();
