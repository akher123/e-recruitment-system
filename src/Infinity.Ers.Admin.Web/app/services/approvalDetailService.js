(function () {
    'use strict';
    angular.module('app').service('approvalDetailService', ['dataConstants', 'apiHttpService', approvalDetailService]);

    function approvalDetailService(dataConstants, apiHttpService) {
        var service = {
            getCadreCircularApprovals: getCadreCircularApprovals,
            getNonCadreCircularApprovals: getNonCadreCircularApprovals,
            getApprovalDetails: getApprovalDetails,
            getCircularReport: getCircularReport,
            getDownlaodFileUrl: getDownlaodFileUrl,
            saveApprovalDetail: saveApprovalDetail
        };

        return service;
        function getCadreCircularApprovals() {
            var url = dataConstants.APPROVAL_URL + 'get-cadre-circular-approvals';
            return apiHttpService.GET(url);
        }
        function getNonCadreCircularApprovals() {
            var url = dataConstants.APPROVAL_URL + 'get-non-cadre-circular-approvals';
            return apiHttpService.GET(url);
        }
        function getApprovalDetails(circularId) {
            var url = dataConstants.APPROVAL_URL + 'get-approval-detail?circularId=' + circularId;
            return apiHttpService.GET(url);
        }
        function getCircularReport(circularId) {
            return dataConstants.CIRCULAR_URL + 'circular-report/' + circularId;
        }
        function getDownlaodFileUrl(fileName) {
            return dataConstants.CIRCULAR_URL + 'download-file/' + fileName;
        }
        function saveApprovalDetail(data) {
            var url = dataConstants.APPROVAL_URL + 'save-approval-detail';
            return apiHttpService.POST(url, data);
        }
    }
})();