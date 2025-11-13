(function () {

    'use strict';

    var controllerId = 'divissionsController';
    angular.module('app').controller(controllerId, divissionsController);
    divissionsController.$inject = ['$routeParams', 'divissionService', 'notificationService', '$location'];

    function divissionsController($routeParams, divissionService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.divissions = [];
        vm.addDivission = addDivission;
        vm.updateDivission = updateDivission;
        vm.deleteDivission = deleteDivission;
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
			divissionService.getDivissions(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.divissions = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addDivission() {
            var url = "/divission-create";
            location.path(url);
        }

        function updateDivission(divission) {
            var url = location.url('/divission-modify/' + divission.divissionId);
            location.path(url.$$url);
        }

        function deleteDivission(divission) {
            divissionService.deleteDivission(divission.divissionId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/divissions');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
