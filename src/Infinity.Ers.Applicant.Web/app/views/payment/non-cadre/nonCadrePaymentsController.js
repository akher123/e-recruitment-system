(function () {
    'use strict';
    var controllerId = 'nonCadrePaymentsController';
    angular.module('app').controller(controllerId, nonCadrePaymentsController);
    nonCadrePaymentsController.$inject = ['$routeParams', 'paymentService', 'notificationService', '$location'];

    function nonCadrePaymentsController($routeParams, paymentService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.nonCadreUnpaidApplications = [];

        vm.doNonCadreApplicationPayment = doNonCadreApplicationPayment;
        init();
        function init() {
            paymentService.getNonCadreUnpaidApplications().then(function (data) {
                vm.nonCadreUnpaidApplications = data.result.nonCadreUnpaidApplications;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function doNonCadreApplicationPayment(applicationId) {
            var url = location.url('/non-cadre-payment-for-applicationId/' + applicationId);
            location.path(url.$$url);
        }
    }
})();
