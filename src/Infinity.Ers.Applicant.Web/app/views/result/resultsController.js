(function () {

    'use strict';
    var controllerId = 'resultsController';
    angular.module('app').controller(controllerId, resultsController);
    resultsController.$inject = ['$routeParams', 'applicantService', 'notificationService', '$location'];

    function resultsController($routeParams, applicantService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.results = [];
      
        init();
        function init() {
            applicantService.getResults().then(function (data) {
                vm.results = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

    }

})();
