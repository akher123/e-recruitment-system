(function () {

    'use strict';

    var controllerId = 'approvalDetailController';
    angular.module('app').controller(controllerId, approvalDetailController);
    approvalDetailController.$inject = ['$routeParams', 'downloadService', 'approvalDetailService', 'notificationService', '$location', '$scope', '$uibModalInstance','circularId'];

    function approvalDetailController($routeParams, downloadService, approvalDetailService, notificationService, location, $scope, $uibModalInstance, circularId) {
        var vm = this;

        vm.loggedInUserRole = "";
        vm.approvalDetail = {};
        vm.approvalDetailForm = {};
        vm.receiverEmployees = [];
        vm.senderEmployees = [];
        vm.save = save;
        vm.close = close;
        vm.cancel = cancel;
        vm.process = [];
        vm.circularId = circularId;
        init();
        function init() {
            approvalDetailService.getApprovalDetails(vm.circularId).then(function (data) {
                vm.approvalDetail = data.result.approvalDetail;
                vm.loggedInUserRole = data.result.loggedInUserRole;
                console.log(vm.loggedInUserRole);
                vm.process = data.result.process;
                vm.receiverEmployees = data.result.receiverEmployees;
                vm.senderEmployees = data.result.senderEmployees;
                if (vm.approvalDetail!=null) {
                    vm.approvalDetail.circularId = vm.circularId;
                }
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function save() {
            insertApproval();
        }
        function insertApproval() {
            approvalDetailService.saveApprovalDetail(vm.approvalDetail).then(function (data) {
                ok();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
           
            var url = "/cadre-circular-approvals";
            location.path(url);
            ok();
        }

        function cancel() {
            $uibModalInstance.dismiss('cancel');
        };
        function ok() {
            $uibModalInstance.close('close');
        };

    }

})();
