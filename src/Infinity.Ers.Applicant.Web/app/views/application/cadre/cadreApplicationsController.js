(function () {
    'use strict';
    var controllerId = 'cadreApplicationsController';
    angular.module('app').controller(controllerId, cadreApplicationsController);
    cadreApplicationsController.$inject = ['$routeParams', 'applicationService','downloadService', 'notificationService', '$location'];

    function cadreApplicationsController($routeParams, applicationService, downloadService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.cadreApplicaitons = [];
        vm.downloadFile = downloadFile;
        vm.getCadreListByCircularId = getCadreListByCircularId;
        init();
        function init() {
            applicationService.getCadreApplications().then(function (data) {
                vm.cadreApplicaitons = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getCadreListByCircularId(circularId) {
            var url = location.url('/cadre-list/' + circularId);
            location.path(url.$$url);
        }
          function downloadFile(circular) {
            var url = applicationService.getDownlaodFileUrl(circular.fileName);
            downloadService.downloadFile(url);
        }
    }
})();
