(function () {

    'use strict';
    var controllerId = 'resumesController';
    angular.module('app').controller(controllerId, resumesController);
    resumesController.$inject = ['applicantService', 'downloadService', 'notificationService', '$location'];

    function resumesController(applicantService, downloadService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.downloadResume = downloadResume;
        vm.applicant = {};
        vm.educationQualifications = [];
        vm.employments = [];
        vm.trainings = [];
        vm.memberships = [];
        vm.age = "";
        vm.title = "My Resume";
        init();
        function init() {
            applicantService.getResume().then(function (data) {             
                vm.applicant = data.result.applicant;
                vm.educationQualifications = data.result.educationQualifications;
                vm.employments = data.result.employments;
                vm.trainings = data.result.trainings;
                vm.memberships = data.result.memberships;    
                vm.age = data.result.age;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function downloadResume() {
            var url = applicantService.downloadResume();
            downloadService.downloadFile(url);
        }


    }

})();
