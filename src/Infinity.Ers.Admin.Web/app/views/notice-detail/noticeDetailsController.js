(function () {
    'use strict';
    var controllerId = 'noticeDetailsController';
    angular.module('app').controller(controllerId, noticeDetailsController);
    noticeDetailsController.$inject = ['$routeParams', 'noticeDetailService','downloadService' ,'notificationService', '$location'];

    function noticeDetailsController($routeParams, noticeDetailService, downloadService,notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.noticeSubGroupId = 0;
        vm.noticeGroupId = 0;
        vm.noticeDetails = [];
        vm.noticeSubGroup = {};
        vm.addNoticeDetail = addNoticeDetail;
        vm.updateNoticeDetail = updateNoticeDetail;
        vm.deleteNoticeDetail = deleteNoticeDetail;
        vm.downloadFile = downloadFile;

        if ($routeParams.noticeSubGroupId !== undefined && $routeParams.noticeSubGroupId !== '') {
            vm.noticeSubGroupId = $routeParams.noticeSubGroupId;
        }
        if ($routeParams.noticeGroupId !== undefined && $routeParams.noticeGroupId !== '') {
            vm.noticeGroupId = $routeParams.noticeGroupId;
        }

        init();
        function init() {
            noticeDetailService.getNoticeDetails(vm.noticeSubGroupId, vm.noticeGroupId).then(function (data) {
                vm.noticeDetails = data.result.noticeDetails;
                vm.noticeSubGroup = data.result.noticeSubGroup;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addNoticeDetail() {
            var url = location.url("/notice-detail-create/" + vm.noticeSubGroupId +'/'+ vm.noticeGroupId);
            location.path(url.$$url);
        }
        function updateNoticeDetail(noticeDetail) {
            var url = location.url('/notice-detail-modify/' + noticeDetail.noticeId + '/' + noticeDetail.noticeSubGroupId);
            location.path(url.$$url);
        }
        function deleteNoticeDetail(noticeDetail) {
            noticeDetailService.deleteNoticeDetail(noticeDetail.noticeId).then(function (data) {
                init();
            });
        }
        function getNoticeDetailByNoticeSubGroup(noticeDetail) {
            var url = location.url('/notice-detail-by-notice-sub-group/' + noticeDetail.noticeId);
            location.path(url.$$url);
        }

        function downloadFile(noticeDetail) {
            var url = noticeDetailService.getDownlaodFileUrl(noticeDetail.fileName);
            downloadService.downloadFile(url);
        }
    }

})();
