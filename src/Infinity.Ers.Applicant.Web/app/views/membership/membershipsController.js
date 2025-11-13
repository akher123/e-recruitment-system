(function () {
  
    'use strict';
    var controllerId = 'membershipsController';
    angular.module('app').controller(controllerId, membershipsController);
    membershipsController.$inject = ['$routeParams', 'membershipService', 'notificationService', '$location'];

    function membershipsController($routeParams, membershipService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.memberships = [];
        vm.addMembership = addMembership;
        vm.updateMembership = updateMembership;
        vm.deleteMembership = deleteMembership;
        vm.total = 0;
        init();
        function init() {
            membershipService.getMemberships().then(function (data) {
                vm.memberships = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addMembership() {
            var url = "/membership-create";
            location.path(url);
        }

        function updateMembership(membership) {
            var url = location.url('/membership-modify/' + membership.membershipId);
            location.path(url.$$url);
        }

        function deleteMembership(membership) {
            membershipService.deleteMembership(membership.membershipId).then(function (data) {
                init();
            });
        }
        }
})();
