(function () {

    'use strict';
    var controllerId = 'employmentsController';
    angular.module('app').controller(controllerId, employmentsController);
    employmentsController.$inject = ['$routeParams', 'employmentService', 'notificationService', '$location'];

    function employmentsController($routeParams, employmentService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.employments = [];
        vm.addEmployment = addEmployment;
        vm.updateEmployment = updateEmployment;
        vm.deleteEmployment = deleteEmployment;
        vm.totalExperiance = "";
        init();
        function init() {
            employmentService.getEmployments().then(function (data) {
                vm.employments = data.result.employments;
                vm.totalExperiance = data.result.totalExperiance;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addEmployment() {
            var url = "/employment-create";
            location.path(url);
        }

        function updateEmployment(employment) {
            var url = location.url('/employment-modify/' + employment.employmentId);
            location.path(url.$$url);
        }

        function deleteEmployment(employment) {
            employmentService.deleteEmployment(employment.employmentId).then(function (data) {
                init();
            });
        }

    }

})();
