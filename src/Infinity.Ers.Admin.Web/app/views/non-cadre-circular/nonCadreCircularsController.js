(function () {

    'use strict';

    var controllerId = 'nonCadreCircularsController';
    angular.module('app').controller(controllerId, nonCadreCircularsController);
    nonCadreCircularsController.$inject = ['$routeParams', 'downloadService', 'nonCadreCircularService', 'notificationService', '$location'];

    function nonCadreCircularsController($routeParams, downloadService, circularService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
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
            circularService.getCirculars(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
             vm.circulars = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addCircular() {
            var url = "/non-cadre-circular-create";
            location.path(url);
        }

        function updateCircular(circular) {
            var url = location.url('/non-cadre-circular-modify/' + circular.circularId);
          location.path(url.$$url);
        }


        function deleteCircular(circular) {
      
          circularService.deleteCircular(circular.circularId).then(function (data) {
                init();
          },   function (errorMessage) {
              notificationService.displayError(errorMessage.message);
          });
        }
        function addcircularDetail(circular) {
            var url = location.url('/non-cadre-circular-details/' + circular.circularId);
            location.path(url.$$url);
        }
     
        function downloadReport(circular) {
            var url = circularService.getCircularReport(circular.circularId);
            console.log(url);
            downloadService.downloadFile(url);
        }
        function pageChanged() {
            var url = location.url('/non-cadre-circulars');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }
        function downloadFile(circular) {
            var url = circularService.getDownlaodFileUrl(circular.fileName);
            downloadService.downloadFile(url);
        }
        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
