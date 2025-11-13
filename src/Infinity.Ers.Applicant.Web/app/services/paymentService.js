(function () {
    'use strict';
    angular.module('app').service('paymentService', ['dataConstants', 'apiHttpService', paymentService]);

    function paymentService(dataConstants, apiHttpService) {
        var service = {
            getNonCadreUnpaidApplications: getNonCadreUnpaidApplications,
            getCadreUnpaidApplications: getCadreUnpaidApplications,
            GetNonCadrePaymentUI: GetNonCadrePaymentUI,
            SaveNonCadrePayment: SaveNonCadrePayment,
            GetCadrePaymentUI: GetCadrePaymentUI,
            SaveCadrePayment: SaveCadrePayment
        };
        return service;

        function getNonCadreUnpaidApplications() {
            var url = dataConstants.PAYMENT_URL + 'get-non-cadre-unpaid-applications';
            return apiHttpService.GET(url);
        }
        function getCadreUnpaidApplications() {
            var url = dataConstants.PAYMENT_URL + 'get-cadre-unpaid-applications';
            return apiHttpService.GET(url);
        }

        function GetNonCadrePaymentUI(applicationId) {
            var url = dataConstants.PAYMENT_URL + 'non-cadre-payment-for-applicationId?applicationId=' + applicationId;
            return apiHttpService.GET(url);
        }

        function SaveNonCadrePayment(data) {
            var url = dataConstants.PAYMENT_URL + 'payment-for-non-cadre-post';
            return apiHttpService.POST(url, data);
        }
       
        function GetCadrePaymentUI(applicationId) {
            var url = dataConstants.PAYMENT_URL + 'cadre-payment-for-applicationId?applicationId=' + applicationId;
            return apiHttpService.GET(url);
        }

        function SaveCadrePayment(data) {
            var url = dataConstants.PAYMENT_URL + 'payment-for-cadre-post';
            return apiHttpService.POST(url, data);
        }
        
    }
})();