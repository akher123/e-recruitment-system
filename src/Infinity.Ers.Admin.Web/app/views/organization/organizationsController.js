(function () {

    'use strict';
    var controllerId = 'organizationsController';
    angular.module('app').controller(controllerId, organizationsController);
    organizationsController.$inject = ['$routeParams', 'organizationService', 'notificationService', '$location'];

    function organizationsController($routeParams, organizationService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.organizations = [];
        vm.addOrganization = addOrganization;
        vm.updateOrganization = updateOrganization;
        vm.deleteOrganization = deleteOrganization;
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
            organizationService.getOrganizations(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.organizations = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addOrganization() {
            var url = "/organization-create";
            location.path(url);
        }

        function updateOrganization(organization) {
            var url = location.url('/organization-modify/' + organization.organizationId);
            location.path(url.$$url);
        }

        function deleteOrganization(organization) {
            organizationService.deleteOrganization(organization.organizationId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/organizations');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
