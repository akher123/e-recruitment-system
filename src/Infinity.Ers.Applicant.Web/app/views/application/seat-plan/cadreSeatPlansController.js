(function () {

    'use strict';
    var controllerId = 'cadreSeatPlansController';
    angular.module('app').controller(controllerId, cadreSeatPlansController);
    cadreSeatPlansController.$inject = ['$routeParams', 'applicationService', 'notificationService', '$location'];

    function cadreSeatPlansController($routeParams, applicationService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.seatPlans = [];
        vm.total = 0;
        init();
        function init() {
            applicationService.getCadreSeatPlans().then(function (data) {
                vm.seatPlans = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
