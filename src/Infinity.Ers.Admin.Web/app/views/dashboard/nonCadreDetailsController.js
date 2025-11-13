(function () {

    'use strict';
    var controllerId = 'nonCadreDetailsController';
    angular.module('app').controller(controllerId, nonCadreDetailsController);
    nonCadreDetailsController.$inject = ['$routeParams', 'dashboardService', 'notificationService', '$location'];

    function nonCadreDetailsController($routeParams, dashboardService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.circularDetailId = 0;
        vm.nonCadreCircularDetails = [];

        if ($routeParams.circularDetailId !== undefined && $routeParams.circularDetailId !== '') {
            vm.circularDetailId = $routeParams.circularDetailId;
            vm.title = 'Non-Cadre Details';
        }

        init();
        function init() {
            dashboardService.getNonCadreCadreCircularDetails(vm.circularDetailId).then(function (data) {
                vm.nonCadreCircularDetails = data.result.nonCadreCircularDetails;
                console.log(vm.nonCadreCircularDetails);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }

})();
