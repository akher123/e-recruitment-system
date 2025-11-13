(function () {
    'use strict';

    var controllerId = 'reportsController';
    angular.module('app').controller(controllerId, reportsController);
    reportsController.$inject = ['$routeParams', 'downloadService', 'reportService', 'notificationService', '$location'];

    function reportsController($routeParams, downloadService, reportService, notificationService, location) {
        var vm = this;
        vm.reports = [];
        vm.reportType = "";
        vm.reportId = 0;
        vm.formats = [{ text: "PDF", value: "pdf" }];
        vm.title = "Report";

        vm.downloadReport = downloadReport;

        init();
        function init() {
            reportService.getReports().then(function (data) {
                vm.reports = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        
        function downloadReport(reportId, format) {
            var url = reportService.getReport(reportId, format);
            downloadService.downloadFile(url);
        }
    }

})();
