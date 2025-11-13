(function () {

    'use strict';

    var controllerId = 'circularsController';
    angular.module('app').controller(controllerId, circularsController);
    circularsController.$inject = ['$routeParams','downloadService', 'circularService', 'notificationService', '$location'];

    function circularsController($routeParams, downloadService, circularService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.currentDate = new Date();
        vm.ministries = [];
        vm.circulars = [];
        vm.addCircular = addCircular;
        vm.updateCircular = updateCircular;
        vm.deleteCircular = deleteCircular;
        vm.pageChanged = pageChanged;
        vm.addcircularDetail = addcircularDetail;
        vm.downloadReport = downloadReport;
        vm.downloadFile = downloadFile;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize =10;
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
            console.log(vm.currentDate );
            circularService.getCirculars(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.circulars = data.result;
                vm.ministries = data.result.ministries;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addCircular() {
            var url = "/circular-create";
            location.path(url);
        }

        function updateCircular(circular) {
          var url = location.url('/circular-modify/' + circular.circularId);
          location.path(url.$$url);
        }


        function deleteCircular(circular) {
          circularService.deleteCircular(circular.circularId).then(function (data) {
                init();
            });
        }
        function addcircularDetail(circular) {
            var url = location.url('/circular-details/' + circular.circularId);
            location.path(url.$$url);
        }
     
        function downloadReport(circular) {
            var url = circularService.getCircularReport(circular.circularId);
            downloadService.downloadFile(url);
        }
        function downloadFile(circular) {
            var url = circularService.getDownlaodFileUrl(circular.fileName);
            downloadService.downloadFile(url);
        }
        function pageChanged() {
          var url = location.url('/circulars');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }
        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
     
    }

})();
