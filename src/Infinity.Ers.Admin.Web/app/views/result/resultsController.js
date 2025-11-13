(function () {

    'use strict';

    var controllerId = 'resultsController';
    angular.module('app').controller(controllerId, resultsController);
    resultsController.$inject = ['$routeParams', 'resultService', 'notificationService', '$location'];

    function resultsController($routeParams, resultService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.results = [];
        vm.addResult = addResult;
        vm.updateResult = updateResult;
        vm.deleteResult = deleteResult;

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
            resultService.getResults(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.results = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addResult() {
            var url = "/result-create";
            location.path(url);
        }

        function updateResult(result) {
            var url = location.url('/result-modify/' + result.resultId);
            location.path(url.$$url);
        }

        function deleteResult(result) {
            resultService.deleteResult(result.resultId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/results');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
