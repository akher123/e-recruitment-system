(function () {

    'use strict';
    var controllerId = 'seatPlansController';
    angular.module('app').controller(controllerId, seatPlansController);
    seatPlansController.$inject = ['$routeParams', 'applicationService', 'notificationService', '$location'];

    function seatPlansController($routeParams, applicationService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.seatPlans = [];
        vm.total = 0;
        init();
        function init() {
            applicationService.getSeatPlans().then(function (data) {
                vm.seatPlans = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
