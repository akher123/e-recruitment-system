(function () {
    'use strict';
    var controllerId = 'circularStatusController';

    angular.module('app').controller(controllerId, circularStatusController);
    circularStatusController.$inject = ['$routeParams', 'downloadService', 'reportService', 'circularService', 'notificationService', '$location'];

    function circularStatusController(routeParams, downloadService, reportService, circularService, notificationService, location) {
        var vm = this;
        vm.circularId = 0;
        vm.circulars = [];
        vm.form = {};
        vm.downloadCircularWiseApplication = downloadCircularWiseApplication;
        vm.downloadNonCadreCircularStatus = downloadNonCadreCircularStatus;
        Init();
        function Init() {
            circularService.getCircularSelectModels().then(function (data) {
                vm.circulars = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function downloadCircularWiseApplication() {
            var url = reportService.dounloadCircularWiseApplicantReport(vm.circularId);
            downloadService.downloadFile(url);
        }

        function downloadNonCadreCircularStatus() {
            var url = reportService.downloadNonCadreCircularStatus(vm.circularId);
            downloadService.downloadFile(url);
        }
        

    }
})();
