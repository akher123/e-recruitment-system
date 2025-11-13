(function () {

    'use strict';
    var controllerId = 'seatPlanDetailsController';
    angular.module('app').controller(controllerId, seatPlanDetailsController);
    seatPlanDetailsController.$inject = ['$routeParams', 'downloadService', 'seatPlanDetailService', 'notificationService', '$location'];

    function seatPlanDetailsController($routeParams, downloadService, seatPlanDetailService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.seatPlanDetails = [];
        vm.basicSeatPlanId = 0;
        vm.addSeatPlanDetail = addSeatPlanDetail;
        vm.updateSeatPlanDetail = updateSeatPlanDetail;
        vm.deleteSeatPlanDetail = deleteSeatPlanDetail;
        vm.getSeatPlanDetail = getSeatPlanDetail;
        vm.downloadCenter = downloadCenterDetail;
        vm.close = close;

        if ($routeParams.basicSeatPlanId !== undefined && $routeParams.basicSeatPlanId !== '') {
            vm.basicSeatPlanId = $routeParams.basicSeatPlanId;
        }

        init();
        function init() {
            seatPlanDetailService.getSeatPlanDetails(vm.basicSeatPlanId).then(function (data) {
                vm.seatPlanDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addSeatPlanDetail() {
            var url = location.url('/seat-plan-detail-create/' + vm.basicSeatPlanId);
            location.path(url.$$url);
        }

        function updateSeatPlanDetail(seatPlanDetail) {
            var url = location.url('/seat-plan-detail-modify/' + seatPlanDetail.seatPlanDetailId + '/' + seatPlanDetail.basicSeatPlanId);
            location.path(url.$$url);
        }

        function deleteSeatPlanDetail(seatPlanDetail) {
            seatPlanDetailService.deleteSeatPlanDetail(seatPlanDetail.seatPlanDetailId).then(function (data) {
                init();
            });
        }

        function getSeatPlanDetail(seatPlanDetail) {
            var url = '/get-seat-plan-detail/' + seatPlanDetail.seatPlanDetailId;
            location.path(url);
        }
        function close() {
            var url = "/basic-seat-plans";
            location.path(url);
        }
        function downloadCenterDetail(seatPlanDetail) {
            var url = seatPlanDetailService.downloadCenterDetail(seatPlanDetail.seatPlanDetailId);
            downloadService.downloadFile(url);
        }

    }

})();
