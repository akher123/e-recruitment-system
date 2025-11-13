(function () {
    'use strict';
    var controllerId = 'activeCircularsController';
    angular.module('app').controller(controllerId, activeCircularsController);
    activeCircularsController.$inject = ['$routeParams', 'applicationService', 'notificationService', '$location'];

    function activeCircularsController($routeParams, applicationService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.activeCirculars = [];
        vm.eligiblePost = [];
        vm.getNotEligeiblePost = getNotEligeiblePost;
        init();
        function init() {
            applicationService.getActiveCirculars().then(function (data) {
                vm.activeCirculars = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function getNotEligeiblePost(circular) {
            applicationService.getNotEligeiblePost(circular.circularId).then(function (data) {
                vm.eligiblePost = data.result;
                if (vm.eligiblePost.length == 0) {
                    notificationService.displayError("No Post Found");
                }
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
     
    }
})();
