(function () {

    'use strict';
    var controllerId = 'cadreAdmitCardsController';
    angular.module('app').controller(controllerId, cadreAdmitCardsController);
    cadreAdmitCardsController.$inject = ['applicationService','downloadService' ,'notificationService','$location'];

    function cadreAdmitCardsController(applicationService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.title = "Cadre Admit Cards";
        vm.cadreAdmitCards = [];

        vm.downloadCadreAdmitCard = downloadCadreAdmitCard;
       
        init();
        function init() {
            applicationService.GetCadreAdmitCard().then(function (data) {
                vm.cadreAdmitCards = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function downloadCadreAdmitCard(applicationId) {
            var url = applicationService.downloadCadreAdmitCard(applicationId);
            downloadService.downloadFile(url);
        }

    }

})();
