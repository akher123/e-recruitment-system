(function () {

    'use strict';
    var controllerId = 'educationalQualificationsController';
    angular.module('app').controller(controllerId, educationalQualificationsController);
    educationalQualificationsController.$inject = ['$routeParams', 'educationalQualificationService', 'notificationService', '$location'];

    function educationalQualificationsController($routeParams, educationalQualificationService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.educationQualifications = [];
        vm.addEducationQualification = addEducationQualification;
        vm.updateEducationQualification = updateEducationQualification;
        vm.deleteEducationQualification = deleteEducationQualification;

        
        init();
        function init() {
            educationalQualificationService.getEducationQualifications().then(function (data) {
                vm.educationQualifications = data.result;
                vm.educationQualification.resultPublishDate = convertDate(vm.educationQualification.resultPublishDate);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addEducationQualification() {
            var url = "/educational-qualification-create";
            location.path(url);
        }

        function updateEducationQualification(educationQualification) {
            var url = location.url('/educational-qualification-modify/' + educationQualification.educationQualificationId);
            location.path(url.$$url);
        }

        function deleteEducationQualification(educationQualification) {
            educationalQualificationService.deleteEducationQualification(educationQualification.educationQualificationId).then(function (data) {
                init();
            });
        }
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;

            }
        }
    }

})();
