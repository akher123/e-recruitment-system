(function () {

    'use strict';
    var controllerId = 'feedBacksController';
    angular.module('app').controller(controllerId, feedBacksController);
    feedBacksController.$inject = ['$routeParams', 'feedBackService', 'notificationService', '$location'];

    function feedBacksController($routeParams, feedBackService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.feedBacks = [];
        init();
        function init() {
            feedBackService.getFeedBacks().then(function (data) {
                vm.feedBacks = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
