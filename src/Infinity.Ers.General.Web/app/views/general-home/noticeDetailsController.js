(function () {
    'use strict';
    var controllerId = 'noticeDetailsController';
    angular.module('app').controller(controllerId, noticeDetailsController);
    noticeDetailsController.$inject == ['$routeParams', 'dataConstants', 'generalNoticeService', 'downloadService','notificationService', '$location'];
    function noticeDetailsController($routeParams, dataConstants, generalNoticeService, downloadService, notificationService, $location) {
        var vm = this;
        vm.noticeSubGroupId = 0;
        vm.noticeDetails = [];
        vm.downloadNoticeFile = downloadNoticeFile;

        if ($routeParams.noticeSubGroupId !== undefined && $routeParams.noticeSubGroupId !=='') {
            vm.noticeSubGroupId = $routeParams.noticeSubGroupId;
        }
        init();
        function init() {
            generalNoticeService.getGetNoticeDetails(vm.noticeSubGroupId).then(function (data) {
                vm.noticeDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function downloadNoticeFile(noticeDetail) {
            var url = generalNoticeService.downloadNoticeFile(noticeDetail.fileName);
            downloadService.downloadFile(url);
        }

    }

})();