(function () {
    'use strict';
    var controllerId = 'circularWiseApplicantsController';

    angular.module('app').controller(controllerId, circularWiseApplicantsController);
    circularWiseApplicantsController.$inject = ['$routeParams', 'downloadService', 'dbfExtractionService', 'circularService', 'notificationService', '$location'];

    function circularWiseApplicantsController(routeParams, downloadService, dbfExtractionService, circularService, notificationService, location) {
        var vm = this;
        vm.circularId = 0;
        vm.circularDetailId = 0;
        vm.circulars = [];
        vm.circularDetails = [];
        vm.circularWiseApplicantsForm = {};
        vm.downloadCircularWiseApplicantsDbf = downloadCircularWiseApplicantsDbf;
        vm.GetCircularDetailByCircular = GetCircularDetailByCircular;

        Init();
        function Init() {
            circularService.getCircularSelectModels().then(function (data) {
                vm.circulars = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function GetCircularDetailByCircular(circularId) {
            circularService.GetCircularDetailByCircular(circularId).then(function (data) {
                vm.circularDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function downloadCircularWiseApplicantsDbf() {
            var url = dbfExtractionService.downloadCircularWiseApplicants(vm.circularId, vm.circularDetailId);

            downloadService.downloadFile(url);
        }

    }
})();
