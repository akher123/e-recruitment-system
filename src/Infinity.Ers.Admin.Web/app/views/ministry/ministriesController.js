(function () {

    'use strict';
    var controllerId = 'ministriesController';
    angular.module('app').controller(controllerId, ministriesController);
    ministriesController.$inject = ['$routeParams', 'ministryService', 'notificationService', '$location'];

    function ministriesController($routeParams, ministryService, notificationService, location) {

        /* jshint validthis:true */
      var vm = this;
        vm.ministries = [];
        vm.addMinistry = addMinistry;
        vm.updateMinistry = updateMinistry;
        vm.deleteMinistry = deleteMinistry;
        vm.pageChanged = pageChanged;
		vm.searchText = "";
		vm.onSearch = onSearch;
        vm.pageSize =10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps!= '') {
          vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
          vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q!= '') {
          vm.searchText = location.search().q;
        }
        init();
		function init() {
            ministryService.getMinistries(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
            vm.ministries = data.result;
            vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addMinistry() {
            var url = "/ministry-create";
            location.path(url);
        }

        function updateMinistry(ministry) {
            var url = location.url('/ministry-modify/' + ministry.ministryId);
          location.path(url.$$url);
        }

        function deleteMinistry(ministry) {
            ministryService.deleteMinistry(ministry.ministryId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
          var url = location.url('/ministries');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
          vm.pageNumber = 1;
          pageChanged();
        }
    }

})();
