(function () {

    'use strict';
    var controllerId = 'applicantsController';
    angular.module('app').controller(controllerId, applicantsController);
    applicantsController.$inject = ['applicantService', 'notificationService','$location'];

    function applicantsController(applicantService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.title = "Personal Information";
        vm.applicant = {};
        vm.buttonText="Update"
        vm.addApplicant = addApplicant;
        init();
        function init() {
            applicantService.getApplicantDetail().then(function (data) {
                vm.applicant = data.result;

                if (vm.applicant != null) {
                    vm.applicant.age = getAge(convertDate(vm.applicant.dateOfBirth));
                }
                //if (vm.applicant.applicantName.length > 0) {
                //    vm.buttonText = "Update"
                //   // notificationService.displaySuccess("Successfully Updated !!");
                //}
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function addApplicant() {
            var url = "/applicant-create";
            location.path(url);
        } 



        function convertDate(inputFormat) {
            function pad(s) { return (s < 10) ? '0' + s : s; }
            var d = new Date(inputFormat);
            return [pad(d.getDate()), pad(d.getMonth() + 1), d.getFullYear()].join('/');
        }

        function getAge(dateString) {

            var now = new Date();

            var yearNow = now.getYear();
            var monthNow = now.getMonth();
            var dateNow = now.getDate();

            var dob = new Date(dateString.substring(6, 10),
                dateString.substring(3, 5) - 1,
                dateString.substring(0, 2));


            var yearDob = dob.getYear();
            var monthDob = dob.getMonth();
            var dateDob = dob.getDate();

            var yearAge = yearNow - yearDob;

            if (monthNow >= monthDob)
                var monthAge = monthNow - monthDob;
            else {
                yearAge--;
                var monthAge = 12 + monthNow - monthDob;
            }

            if (dateNow >= dateDob)
                var dateAge = dateNow - dateDob;
            else {
                monthAge--;
                var dateAge = 31 + dateNow - dateDob;

                if (monthAge < 0) {
                    monthAge = 11;
                    yearAge--;
                }
            }

            return yearAge + 'y ' + monthAge + 'm ' + dateAge + 'd';
        }
    }

    

})();
