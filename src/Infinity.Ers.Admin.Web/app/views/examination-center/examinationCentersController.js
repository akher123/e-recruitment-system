(function () {

    'use strict';

    var controllerId = 'examinationCentersController';
    angular.module('app').controller(controllerId, examinationCentersController);
    examinationCentersController.$inject = ['$routeParams', 'examinationCenterService', 'notificationService', '$location'];

    function examinationCentersController($routeParams, examinationCenterService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.examinationCenters = [];
        vm.addExaminationCenter = addExaminationCenter;
        vm.updateExaminationCenter = updateExaminationCenter;
        vm.deleteExaminationCenter = deleteExaminationCenter;
        vm.pageChanged = pageChanged;
		vm.searchText = "";
		vm.onSearch = onSearch;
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
			examinationCenterService.getExaminationCenters(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.examinationCenters = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addExaminationCenter() {
            var url = "/examination-center-create";
            location.path(url);
        }

        function updateExaminationCenter(examinationCenter) {
            var url = location.url('/examination-center-modify/' + examinationCenter.examinationCenterId);
            location.path(url.$$url);
        }

        function deleteExaminationCenter(examinationCenter) {
            examinationCenterService.deleteExaminationCenter(examinationCenter.examinationCenterId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/examination-centers');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

		function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
