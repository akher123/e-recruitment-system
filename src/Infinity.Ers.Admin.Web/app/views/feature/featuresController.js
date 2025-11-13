(function () {

    'use strict';

    var controllerId = 'featuresController';
    angular.module('app').controller(controllerId, featuresController);
    featuresController.$inject = ['$routeParams', 'downloadService', 'featureService', 'notificationService', '$location'];

    function featuresController($routeParams, downloadService, featureService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.features = [];
        vm.addFeature = addFeature;
        vm.updateFeature = updateFeature;
        vm.deleteFeature = deleteFeature;
        vm.pageChanged = pageChanged;
        vm.onSearch = onSearch;
        vm.searchText = "";
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        vm.downloadFeaturesReport = downloadFeaturesReport;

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
            featureService.getFeatures(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.features = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addFeature() {
            var url = "/feature-create";
            location.path(url);
        }

        function updateFeature(feature) {
            var url = location.url('/feature-modify/' + feature.featureId);
            location.path(url.$$url);
        }

        function deleteFeature(feature) {
            featureService.deleteFeature(feature.featureId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/features');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

        function downloadFeaturesReport() {
            var url = featureService.downloadFeaturesReport();
            downloadService.downloadFile(url);
        }

    }

})();
