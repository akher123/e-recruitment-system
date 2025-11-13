(function () {

    'use strict';
    var controllerId = 'nonCadreApplicationFormDownloadsController';
    angular.module('app').controller(controllerId, nonCadreApplicationFormDownloadsController);
    nonCadreApplicationFormDownloadsController.$inject = ['applicationService', 'downloadService', 'notificationService', '$location'];

    function nonCadreApplicationFormDownloadsController(applicationService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.title = "Non-Cadre Application Forms";
        vm.aplicationForms = [];
        vm.gotoNonCadreApplicantions = gotoNonCadreApplicantions;
        vm.downloadNonCadreApplicationForm = downloadNonCadreApplicationForm;
        init();
        function init() {
            applicationService.getNonCadreApplicationList().then(function (data) {
                vm.aplicationForms = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function downloadNonCadreApplicationForm(applicationId, circularDetailId) {
            var url = applicationService.downloadNonCadreApplicationForm(applicationId, circularDetailId);
            downloadService.downloadFile(url);

        }
        function gotoNonCadreApplicantions() {
            var url = "/non-cadres";
            location.path(url);
        }
    }

})();
