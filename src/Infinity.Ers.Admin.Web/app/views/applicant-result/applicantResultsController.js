(function () {

    'use strict';
    var controllerId = 'applicantResultsController';
    angular.module('app').controller(controllerId, applicantResultsController);
    applicantResultsController.$inject = ['$routeParams', 'applicantResultService', 'downloadService', 'notificationService', '$location'];

    function applicantResultsController($routeParams, applicantResultService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.applicantResults = [];
        vm.addApplicantResult = addApplicantResult;
        vm.updateApplicantResult = updateApplicantResult;
        vm.deleteApplicantResult = deleteApplicantResult;
        vm.pageChanged = pageChanged;
        vm.processOneApplicantResult = processOneApplicantResult;
        vm.gotoTempApplicantResult = gotoTempApplicantResult;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        if (location.search().ps !== undefined && location.search().ps !== null && location.search().ps !== '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn !== null && location.search().pn !== '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q !== null && location.search().q !== '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            applicantResultService.getApplicantResults(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
              
                vm.applicantResults = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addApplicantResult() {
            var url = "/applicant-result-create";
            location.path(url);
        }

        function updateApplicantResult(applicantResult) {
            var url = location.url('/applicant-result-modify/' + applicantResult.applicantResultId);
            location.path(url.$$url);
        }

        function deleteApplicantResult(applicantResult) {
            applicantResultService.deleteApplicantResult(applicantResult.applicantResultId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/seat-plans');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        //function downloadSeatPlanReport() {
        //    var url = seatPlanService.downloadSeatPlanReport();
        //    downloadService.downloadFile(url);

        //}

        function processOneApplicantResult(result) {
    
            applicantResultService.processOneApplicantResult(result.applicantResultId, result).then(function (data) {
                notificationService.displaySuccess("Result successfully porcessed !");
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

        function gotoTempApplicantResult(result) {
            var url = location.url('/temp-applicant-results/' + result.applicantResultId);
            location.path(url.$$url);
           
        }
       
    }

})();
