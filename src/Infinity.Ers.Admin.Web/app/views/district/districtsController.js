(function () {

    'use strict';

    var controllerId = 'districtsController';
    angular.module('app').controller(controllerId, districtsController);
    districtsController.$inject = ['$routeParams', 'districtService', 'notificationService', '$location'];

    function districtsController($routeParams, districtService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.districts = [];
        vm.addDistrict = addDistrict;
        vm.updateDistrict = updateDistrict;
        vm.deleteDistrict = deleteDistrict;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = searchDistrict;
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
            districtService.getDistricts(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.districts = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addDistrict() {
            var url = "/district-create";
            location.path(url);
        }

        function updateDistrict(district) {
            var url = location.url('/district-modify/' + district.districtId);
            location.path(url.$$url);
        }

        function deleteDistrict(district) {
            districtService.deleteDistrict(district.districtId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/districts');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function searchDistrict() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
