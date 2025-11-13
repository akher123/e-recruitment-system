(function () {

    'use strict';

    var controllerId = 'upazillasController';
    angular.module('app').controller(controllerId, upazillasController);
    upazillasController.$inject = ['$routeParams', 'upazillaService', 'notificationService', '$location'];

    function upazillasController($routeParams, upazillaService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.upazillas = [];
        vm.addUpazilla = addUpazilla;
        vm.updateUpazilla = updateUpazilla;
        vm.deleteUpazilla = deleteUpazilla;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = searchUpazilla;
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
            upazillaService.getUpazillas(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.upazillas = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addUpazilla() {
            var url = "/upazilla-create";
            location.path(url);
        }

        function updateUpazilla(upazilla) {
            var url = location.url('/upazilla-modify/' + upazilla.upazillaId);
            location.path(url.$$url);
        }

        function deleteUpazilla(upazilla) {
            upazillaService.deleteUpazilla(upazilla.upazillaId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/upazillas');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function searchUpazilla() {
            vm.pageNumber = 1;
            pageChanged();
        }

    }

})();
