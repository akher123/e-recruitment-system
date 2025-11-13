(function () {

    'use strict';
    var controllerId = 'cadrePaymentsController';
    angular.module('app').controller(controllerId, cadrePaymentsController);
    cadrePaymentsController.$inject = ['$routeParams', 'paymentService', 'notificationService', '$location'];

    function cadrePaymentsController($routeParams, paymentService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.cadreUnpaidApplications = [];
        vm.doCadreApplicationPayment = doCadreApplicationPayment;
        init();
        function init() {
            paymentService.getCadreUnpaidApplications().then(function (data) {
                vm.cadreUnpaidApplications = data.result.cadreUnpaidApplications;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function doCadreApplicationPayment(applicationId) {
            var url = location.url('/cadre-payment-for-applicationId/' + applicationId);
            location.path(url.$$url);
        }
    }
})();
