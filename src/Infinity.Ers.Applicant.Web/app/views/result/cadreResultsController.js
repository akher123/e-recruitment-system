(function () {

    'use strict';
    var controllerId = 'cadreResultsController';
    angular.module('app').controller(controllerId, cadreResultsController);
    cadreResultsController.$inject = ['$routeParams', 'applicantService', 'notificationService', '$location'];

    function cadreResultsController($routeParams, applicantService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.results = [];
      
        init();
        function init() {
            applicantService.getCadreResults().then(function (data) {
                vm.results = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

    }

})();
