(function () {

    'use strict';
    var controllerId = 'designationsController';
    angular.module('app').controller(controllerId, designationsController);
    designationsController.$inject = ['$routeParams', 'designationService', 'notificationService', '$location'];

    function designationsController($routeParams, designationService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.designations = [];
        vm.addDesignation = addDesignation;
        vm.updateDesignation = updateDesignation;
        vm.deleteDesignation = deleteDesignation;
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
            designationService.getDesignations(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.designations = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addDesignation() {
            var url = "/designation-create";
            location.path(url);
        }

        function updateDesignation(designation) {
            var url = location.url('/designation-modify/' + designation.designationId);
            location.path(url.$$url);
        }

        function deleteDesignation(designation) {
            designationService.deleteDesignation(designation.designationId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/designations');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
