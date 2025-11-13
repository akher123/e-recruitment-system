(function () {

    'use strict';

    var controllerId = 'nonCadreCularApprovalsController';
    angular.module('app').controller(controllerId, nonCadreCularApprovalsController);
    nonCadreCularApprovalsController.$inject = ['$routeParams', 'downloadService', 'approvalDetailService', 'notificationService', '$location', '$uibModal'];

    function nonCadreCularApprovalsController($routeParams, downloadService, approvalDetailService, notificationService, location, $uibModal) {

        /* jshint validthis:true */
        var vm = this;
        vm.circulars = [];
        vm.approvedDetail = approvedDetail;
        vm.downloadReport = downloadReport;
        vm.downloadFile = downloadFile;
        init();
        function init() {
            approvalDetailService.getNonCadreCircularApprovals().then(function (data) {
                vm.circulars = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    
        function downloadReport(circular) {
            var url = approvalDetailService.getCircularReport(circular.circularId);
            downloadService.downloadFile(url);
        }
        function downloadFile(circular) {
            var url = approvalDetailService.getDownlaodFileUrl(circular.fileName);
            downloadService.downloadFile(url);
        }


        function approvedDetail(circular) {
            var modalInstance = $uibModal.open({
                animation: true,
                templateUrl: 'app/views/approval-detail/approval-detail-add.html',
                controller: 'approvalDetailController',
                controllerAs: 'vm',
                size: 'md',
                backdropClick: false,
                resolve: {
                    circularId: function () {
                        return circular.circularId;
                    }
                }
            });
            modalInstance.result.then(function () {
                init();
            });


        };

    }

})();
