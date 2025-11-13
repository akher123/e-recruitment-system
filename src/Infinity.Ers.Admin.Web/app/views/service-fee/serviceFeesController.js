(function () {

    'use strict';

    var controllerId = 'serviceFeesController';
    angular.module('app').controller(controllerId, serviceFeesController);
    serviceFeesController.$inject = ['$routeParams', 'serviceFeeService', 'notificationService', '$location'];

    function serviceFeesController($routeParams, serviceFeeService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.serviceFees = [];
        vm.addServiceFee = addServiceFee;
        vm.updateServiceFee = updateServiceFee;
        vm.deleteServiceFee = deleteServiceFee;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = search;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            serviceFeeService.getServiceFees(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.serviceFees = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addServiceFee() {
            var url = "/service-fee-create";
            location.path(url);
        }

        function updateServiceFee(serviceFee) {
            var url = location.url('/service-fee-modify/' + serviceFee.serviceFeeId);
            location.path(url.$$url);
        }

        function deleteServiceFee(serviceFee) {
            serviceFeeService.deleteServiceFee(serviceFee.serviceFeeId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/service-fees');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function search() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
