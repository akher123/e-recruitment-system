(function () {
    'use strict';
    var controllerId = 'nonCadreCircularStatusController';

    angular.module('app').controller(controllerId, nonCadreCircularStatusController);
    nonCadreCircularStatusController.$inject = ['$routeParams', 'downloadService', 'reportService', 'circularService', 'notificationService', '$location'];

    function nonCadreCircularStatusController(routeParams, downloadService, reportService, circularService, notificationService, location) {
        var vm = this;
        vm.circularId = 0;
        vm.circulars = [];
        const circularType = 2;
        vm.form = {};
        vm.downloadNonCadreCircularStatus = downloadNonCadreCircularStatus;
        Init();
        function Init() {
            circularService.getCircularByCircularType(circularType).then(function (data) {
                vm.circulars = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };



        function downloadNonCadreCircularStatus() {
            var url = reportService.downloadNonCadreCircularStatus(vm.circularId);
            downloadService.downloadFile(url);
        }


    }



})();
