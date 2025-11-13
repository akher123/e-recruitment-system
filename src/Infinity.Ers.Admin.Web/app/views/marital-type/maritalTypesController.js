(function () {

    'use strict';

    var controllerId = 'maritalTypesController';
    angular.module('app').controller(controllerId, maritalTypesController);
    maritalTypesController.$inject = ['$routeParams', 'maritalTypeService', 'notificationService', '$location'];

    function maritalTypesController($routeParams, maritalTypeService, notificationService, location) {
     
        /* jshint validthis:true */
        var vm = this;
        vm.maritalTypes = [];
        vm.addMaritalType = addMaritalType;
        vm.updateMaritalType = updateMaritalType;
        vm.deleteMaritalType = deleteMaritalType;
        vm.pageChanged = pageChanged;
        vm.onSearch = onSearch;
        vm.searchText = "";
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
            maritalTypeService.getMaritalTypes(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.maritalTypes = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addMaritalType() {
            var url = "/marital-type-create";
            location.path(url);
        }

        function updateMaritalType(maritalType) {
            var url = location.url('/marital-type-modify/' + maritalType.maritalTypeId);
            location.path(url.$$url);
        }

        function deleteMaritalType(maritalType) {
            maritalTypeService.deleteMaritalType(maritalType.maritalTypeId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/marital-types');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
