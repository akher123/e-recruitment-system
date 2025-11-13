(function () {

    'use strict';
    var controllerId = 'nonCadreCircularDetailsController';
    angular.module('app').controller(controllerId, nonCadreCircularDetailsController);
    nonCadreCircularDetailsController.$inject = ['$routeParams','circularService' ,'circularDetailService', 'notificationService', '$location'];

    function nonCadreCircularDetailsController($routeParams, circularService, circularDetailService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.circularDetails = [];
        vm.circularId = 0;
        vm.circular = {};
        vm.addCircularDetail = addCircularDetail;
        vm.updateCircularDetail = updateCircularDetail;
        vm.deleteCircularDetail = deleteCircularDetail;
        vm.pageChanged = pageChanged;
        vm.close = close;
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
        if ($routeParams.circularId !== undefined && $routeParams.circularId !== '') {
            vm.circularId = $routeParams.circularId;
          
        }
        init();
        function init() {
            circularDetailService.getCircularDetails(vm.circularId, vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.circularDetails = data.result;
                vm.total = data.total;
               // getCircular();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addCircularDetail() {
            var url = location.url("/non-cadre-circular-detail-create/" + vm.circularId);
            location.path(url.$$url);
        }

        function updateCircularDetail(circularDetail) {
            var url = location.url('/non-cadre-circular-detail-modify/' + circularDetail.circularDetailId + "/" + vm.circularId);
          location.path(url.$$url);
        }

        function deleteCircularDetail(circularDetail) {
            circularDetailService.deleteCircularDetail(circularDetail.circularDetailId).then(function (data) {
                init();
            });
        }
        function pageChanged() {
            var url = location.url('/non-cadre-circular-details/' + vm.circularId);
            location.path(url.$$url).search('pn', vm.pageNumber).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
        function close() {
            var url = "/non-cadre-circulars";
            location.path(url);
        }
        function getCircular() {
            circularService.getCircular(vm.circularId).then(function (data) {
                vm.circular = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }

})();
