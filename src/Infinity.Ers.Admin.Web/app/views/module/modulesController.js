(function () {

    'use strict';

    var controllerId = 'modulesController';
    angular.module('app').controller(controllerId, modulesController);
    modulesController.$inject = ['$routeParams', 'downloadService', 'moduleService', 'notificationService', '$location'];

    function modulesController($routeParams, downloadService, moduleService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.modules = [];
        vm.addModule = addModule;
        vm.updateModule = updateModule;
        vm.deleteModule = deleteModule;
        vm.pageChanged = pageChanged;
        vm.onSearch = onSearch;
        vm.searchText = "";
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        vm.downloadModuleReport = downloadModuleReport;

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
            moduleService.getModules(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.modules = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addModule() {
            var url = "/module-create";
            location.path(url);
        }

        function updateModule(module) {
            var url = location.url('/module-modify/' + module.moduleId);
            location.path(url.$$url);
        }

        function deleteModule(module) {
            moduleService.deleteModule(module.moduleId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/modules');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }


        function downloadModuleReport() {
            var url = moduleService.downloadModuleReport();
            downloadService.downloadFile(url);
        }

    }

})();
