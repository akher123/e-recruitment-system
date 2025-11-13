(function () {

    'use strict';
    var controllerId = 'applicantTempResultsController';
    angular.module('app').controller(controllerId, applicantTempResultsController);
    applicantTempResultsController.$inject = ['$routeParams', 'applicantResultService', 'notificationService', '$location'];

    function applicantTempResultsController($routeParams, applicantResultService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.tmpApplicantResults = [];
        vm.processFinalApplicantResult = processFinalApplicantResult;
        if ($routeParams.applicantResultId !== undefined && $routeParams.applicantResultId !== '') {
            vm.applicantResultId = $routeParams.applicantResultId;
            vm.saveButtonText = 'Update';
            vm.title = 'Processed Result';
        }

        init();
        function init() {
            applicantResultService.getTempApplicantResults(vm.applicantResultId ).then(function (data) {
                vm.tmpApplicantResults = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

      
        function processFinalApplicantResult() {
            applicantResultService.processFinalApplicantResult(vm.applicantResultId).then(function (data) {
                notificationService.displaySuccess("Result successfully porcessed !");
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

    }

})();
