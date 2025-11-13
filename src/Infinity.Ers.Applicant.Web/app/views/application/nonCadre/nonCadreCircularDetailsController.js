(function () {
    'use strict';
    var controllerId = 'nonCadreCircularDetailsController';
    angular.module('app').controller(controllerId, nonCadreCircularDetailsController);
    nonCadreCircularDetailsController.$inject = ['$routeParams', 'applicationService', 'notificationService', '$location'];

    function nonCadreCircularDetailsController($routeParams, applicationService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.nonCadreCircularDetail = [];
        vm.circularId = 0;
        //vm.getNonCadreApplicationForm = getNonCadreApplicationForm;
        vm.viewNonCadreApplicationForm = viewNonCadreApplicationForm;

        if ($routeParams.circularId !== undefined && $routeParams.circularId !== '') {
            vm.circularId = $routeParams.circularId;

        }
        init();
        function init() {
            applicationService.getNonCadreCircularDetail(vm.circularId).then(function (data) {
                vm.nonCadreCircularDetail = data.result;
                console.log(vm.nonCadreCircularDetail);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function viewNonCadreApplicationForm(circularDetailId) {
            var url = location.url('/non-cadre-application-form/' + circularDetailId);
            console.log(url)
            location.path(url.$$url);
        }

    }
})();
