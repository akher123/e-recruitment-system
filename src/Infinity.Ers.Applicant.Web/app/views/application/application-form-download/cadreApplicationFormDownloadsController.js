(function () {

    'use strict';
    var controllerId = 'cadreApplicationFormDownloadsController';
    angular.module('app').controller(controllerId, cadreApplicationFormDownloadsController);
    cadreApplicationFormDownloadsController.$inject = ['applicationService', 'downloadService', 'notificationService', '$location'];

    function cadreApplicationFormDownloadsController(applicationService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.title = "Cadre Application Forms";
        vm.aplicationForms = [];
        vm.gotoCadreApplicantions = gotoCadreApplicantions;
        vm.downloadCadreApplicationForm = downloadCadreApplicationForm;
        init();
        function init() {
            applicationService.getCadreApplicationList().then(function (data) {
                vm.aplicationForms = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function downloadCadreApplicationForm(applicationId) {
            var url = applicationService.downloadCadreApplicationForm(applicationId);
            downloadService.downloadFile(url);

        }

        function gotoCadreApplicantions() {
            var url = "/cadres";
            location.path(url);
        }
    }

})();
