(function () {
    'use strict';
    angular.module('app').service('reportService', ['dataConstants', 'apiHttpService', reportService]);

    function reportService(dataConstants, apiHttpService) {
        var service = {
            getReports: getReports,
            getReport: getReport,
            getApplicantEligiblePostReport: getApplicantEligiblePostReport,
            dounloadCircularWiseApplicantReport: dounloadCircularWiseApplicantReport,
            downloadNonCadreCircularStatus: downloadNonCadreCircularStatus
        };

        return service;
        function getReports() {
            var url = dataConstants.REPORT_URL + 'get-reports';
            return apiHttpService.GET(url);
        }
        
        function getReport(reportId, format) {
            return dataConstants.REPORT_URL + 'get-report?reportId=' + reportId + '&format=' + format;
        }
        function getApplicantEligiblePostReport(circularId, userRefId, estatus, format) {
            return dataConstants.REPORT_URL + 'get-applicant-eligible-post-report?circularId=' + circularId + '&userRefId=' + userRefId + '&estatus=' + estatus+ '&format=' + format;
        }

      
        function dounloadCircularWiseApplicantReport(circularId) {
            return dataConstants.REPORT_URL + 'get-circular-wise-application-report?circularId=' + circularId
        }
        function downloadNonCadreCircularStatus(circularId) {
            return dataConstants.REPORT_URL + 'get-non-cadre-circular-status-report?circularId=' + circularId 
        }
        
    }
})();