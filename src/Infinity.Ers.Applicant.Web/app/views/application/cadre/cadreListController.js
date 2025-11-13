(function () {
    'use strict';
    var controllerId = 'cadreListController';
    angular.module('app').controller(controllerId, cadreListController);
    cadreListController.$inject = ['$routeParams', '$rootScope', 'applicationService', 'dashboardService','notificationService', '$location'];

    function cadreListController($routeParams, $rootScope, applicationService, dashboardService, notificationService, location) {
        /* jshint validthis:true */

        var vm = this;
        vm.cadreList = [];
        vm.cadreChoiceList = [];
        vm.circularId = 0;
        vm.cadreTypeId = 0;
        vm.application = {};
        vm.cadreApplicationForm = {};
        vm.getChoiceList = getChoiceList;
  
        vm.save = save;
        vm.chosenCadrePost = [];
        if ($routeParams.circularId !== undefined && $routeParams.circularId !== '') {
            vm.circularId = $routeParams.circularId;
        }

        init();
        function init() {
            applicationService.getCadreList(vm.circularId).then(function (data) {
                vm.cadreList = data.result.cadreTypes;
                vm.application = data.result.application;
                vm.examCenters = data.result.examCenters;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getChoiceList() {
            applicationService.getChoiceList(vm.cadreTypeId, vm.circularId).then(function (data) {
                vm.cadreChoiceList = data.result;
                vm.chosenCadrePost = [];
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function save() {
            vm.application.applicationDetails = vm.chosenCadrePost;
            vm.application.circularId = vm.circularId;
            vm.application.cadreTypeId = vm.cadreTypeId;
            console.log(vm.application);
            applicationService.saveCadreApplication(vm.application).then(function (data) {
                dashboardService.getDashboardData().then(function (data) {
                    $rootScope.applicantDashboard = data.result;

                })
                close();
               
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
     
        function close() {
            var url = '/cadre-application-list';
            location.path(url);
        }
     
    }


})();
