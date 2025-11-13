(function () {
    'use strict';
    var controllerId = 'generalHomesController';
    angular.module('app').controller(controllerId, generalHomesController);
    generalHomesController.$inject = ['$routeParams', 'dataConstants', 'generalNoticeService', 'notificationService', '$location'];

    function generalHomesController($routeParams, dataConstants, generalNoticeService, notificationService, location) {
        var vm = this;
        vm.noticeGroups = [];
        vm.getNoticeDetail = getNoticeDetail;
        init();
        function init() {
            generalNoticeService.getGetNoticeGroups().then(function (data) {
                vm.noticeGroups = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getNoticeDetail(ntcsugp) {
            var url = location.url('/notice-details/' + ntcsugp.noticeSubGroupId);
            location.path(url.$$url);

        }
    }

})();