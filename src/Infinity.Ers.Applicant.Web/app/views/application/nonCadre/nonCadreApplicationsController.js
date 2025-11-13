(function () {
    'use strict';
    var controllerId = 'nonCadreApplicationsController';
    angular.module('app').controller(controllerId, nonCadreApplicationsController);
    nonCadreApplicationsController.$inject = ['$routeParams', 'applicationService','downloadService', 'notificationService', '$location'];

    function nonCadreApplicationsController($routeParams, applicationService, downloadService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.nonCadreApplicaitons = [];
        vm.downloadFile = downloadFile;
        vm.getNonCadreCircularDetail = getNonCadreCircularDetail;
        init();
        function init() {
            applicationService.getNonCadreApplications().then(function (data) {
                vm.nonCadreApplicaitons = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getNonCadreCircularDetail(circularId) {
            var url = location.url('/non-cadre-circular-post/' + circularId);
            location.path(url.$$url);
        }
        function downloadFile(circular) {
            var url = applicationService.getDownlaodFileUrl(circular.fileName);
            downloadService.downloadFile(url);
        }
    }
})();
