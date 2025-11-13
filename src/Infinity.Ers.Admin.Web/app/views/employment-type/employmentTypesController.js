(function () {

    'use strict';

    var controllerId = 'employmentTypesController';
    angular.module('app').controller(controllerId, employmentTypesController);
    employmentTypesController.$inject = ['$routeParams', 'employmentTypeService', 'notificationService', '$location'];

    function employmentTypesController($routeParams, employmentTypeService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.employmentTypes = [];
        vm.addEmploymentType = addEmploymentType;
        vm.updateEmploymentType = updateEmploymentType;
        vm.deleteEmploymentType = deleteEmploymentType;
        vm.pageChanged = pageChanged;
		vm.searchText = "";
		vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps !== null && location.search().ps !== '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn !== null && location.search().pn !== '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q !== null && location.search().q !== '') {
            vm.searchText = location.search().q;
        }
        init();
		function init() {
			employmentTypeService.getEmploymentTypes(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.employmentTypes = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addEmploymentType() {
            var url = "/employment-type-create";
            location.path(url);
        }

        function updateEmploymentType(employmentType) {
            var url = location.url('/employment-type-modify/' + employmentType.employmentTypeId);
            location.path(url.$$url);
        }

        function deleteEmploymentType(employmentType) {
            employmentTypeService.deleteEmploymentType(employmentType.employmentTypeId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/employment-types');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
