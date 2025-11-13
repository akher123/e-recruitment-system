(function () {

    'use strict';

    var controllerId = 'dbfExtractionsController';
    angular.module('app').controller(controllerId, dbfExtractionsController);
    dbfExtractionsController.$inject = ['$routeParams', 'downloadService', 'dbfExtractionService', 'notificationService', '$location'];

    function dbfExtractionsController($routeParams, downloadService, dbfExtractionService, notificationService, location) {
        var vm = this;
        vm.dbfList = [];
        vm.id = 0;
        vm.title = "DataBase File Extractions";
        vm.downloadDbfExtractions = downloadDbfExtractions;
        vm.dbfForm = {};
        init();
        function init() {
            dbfExtractionService.getDbfExtractions().then(function (data) {
                vm.dbfList = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function downloadDbfExtractions() {
            var url = dbfExtractionService.downloadDbfExtractions(vm.id);
            downloadService.downloadFile(url);
        }
    }

})();
