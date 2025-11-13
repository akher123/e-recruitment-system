(function () {

    'use strict';

    var controllerId = 'freedomFightersController';
    angular.module('app').controller(controllerId, freedomFightersController);
    freedomFightersController.$inject = ['$routeParams', 'freedomFighterService', 'notificationService', '$location'];

    function freedomFightersController($routeParams, freedomFighterService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.freedomFighters = [];
        vm.addFreedomFighter = addFreedomFighter;
        vm.updateFreedomFighter = updateFreedomFighter;
        vm.deleteFreedomFighter = deleteFreedomFighter;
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
			freedomFighterService.getFreedomFighters(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.freedomFighters = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addFreedomFighter() {
            var url = "/freedom-fighter-create";
            location.path(url);
        }

        function updateFreedomFighter(freedomFighter) {
            var url = location.url('/freedom-fighter-modify/' + freedomFighter.freedomFighterId);
            location.path(url.$$url);
        }

        function deleteFreedomFighter(freedomFighter) {
            freedomFighterService.deleteFreedomFighter(freedomFighter.freedomFighterId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
			var url = location.url('/freedom-fighters');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
