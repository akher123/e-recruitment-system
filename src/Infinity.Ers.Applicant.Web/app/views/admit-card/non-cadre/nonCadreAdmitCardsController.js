(function () {

    'use strict';
    var controllerId = 'nonCadreAdmitCardsController';
    angular.module('app').controller(controllerId, nonCadreAdmitCardsController);
    nonCadreAdmitCardsController.$inject = ['applicationService','downloadService', 'notificationService','$location'];

    function nonCadreAdmitCardsController(applicationService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.title = "Non-Cadre Admit Cards";
        vm.nonCadreAdmitCards = [];
        vm.downloadNonCadreAdmitCard = downloadNonCadreAdmitCard;
       
        init();
        function init() {
            applicationService.GetNonCadreAdmitCard().then(function (data) {
                vm.nonCadreAdmitCards = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function downloadNonCadreAdmitCard(applicationId) {
            var url = applicationService.downloadNonCadreAdmitCard(applicationId);
            downloadService.downloadFile(url);

        }
    }

})();
