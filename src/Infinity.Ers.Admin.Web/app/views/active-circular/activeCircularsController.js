(function () {
    'use strict';
    var controllerId = 'activeCircularsController';
    angular.module('app').controller(controllerId, activeCircularsController);
    activeCircularsController.$inject = ['$routeParams', 'circularService', 'reportService','downloadService', 'notificationService', '$location'];

    function activeCircularsController($routeParams, circularService, reportService, downloadService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.activeCirculars = [];
        vm.eligiblePost = [];
        vm.downloadReport = downloadReport;
        init();
        function init() {
            circularService.getActiveCirculars().then(function (data) {
                vm.activeCirculars = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
      

        function downloadReport(circular) {
            if (circular.userRefId != undefined && circular.circularId > 0)
            {
                if (circular.userRefId.length == 16) {
                    var url = reportService.getApplicantEligiblePostReport(circular.circularId, circular.userRefId, circular.isActive, 'pdf');
                    downloadService.downloadFile(url);
                } else {
                    notificationService.displayError("User ID is only 16 Charater");
                }
              
            } else {
                notificationService.displayError("Please Enter valid user ID");
            }
             
            }
        
     
    }
})();
