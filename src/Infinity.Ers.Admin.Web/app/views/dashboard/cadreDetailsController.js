(function () {

    'use strict';
    var controllerId = 'cadreDetailsController';
    angular.module('app').controller(controllerId, cadreDetailsController);
    cadreDetailsController.$inject = ['$routeParams', 'dashboardService', 'notificationService', '$location'];

    function cadreDetailsController($routeParams, dashboardService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.circularId = 0;
        vm.cadreCircularDetails = [];

        if ($routeParams.circularId !== undefined && $routeParams.circularId !== '') {
            vm.circularId = $routeParams.circularId;
            vm.title = 'Cadre Details';
        }

        init();
        function init() {
            dashboardService.getCadreCircularDetails(vm.circularId).then(function (data) {
                vm.cadreCircularDetails = data.result.cadreCircularDetails;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }

})();
