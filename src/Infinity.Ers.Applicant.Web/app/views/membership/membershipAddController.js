(function () {

    'use strict';

    var controllerId = 'membershipAddController';

    angular.module('app').controller(controllerId, membershipAddController);
    membershipAddController.$inject = ['$routeParams', 'membershipService', 'notificationService', '$location'];

    function membershipAddController(routeParams, membershipService, notificationService, location) {
        var vm = this;
        vm.membershipId = 0;
        vm.title = 'Membership Add';
        vm.membership = {};
        vm.organzations  = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.membershipForm = {};

        if (routeParams.membershipId !== undefined && routeParams.membershipId !== '') {
            vm.membershipId = routeParams.membershipId;
            vm.saveButtonText = 'Update';
            vm.title = 'Membership Update';
        }
        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1,
            formatYear: 'yy'
        };

        vm.startDateOptions = {
            dateDisabled: startDateDisabled,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(1970, 1, 1),
            startingDay: 1
        };
        function  startDateDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }

        vm.startDatePopUp = {
            opened: false
        };


        vm.startDateOpen = function () {
            vm.startDatePopUp.opened = true;
        };
         function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;

            }
        }
        Init();
        function Init() {
            
            membershipService.getMembership(vm.membershipId).then(function (data) {
                vm.membership = data.result.membership;
                vm.organzations = data.result.organzations;
                vm.membership.startDate =convertDate(vm.membership.startDate);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.membershipId !== 0 && vm.membershipId !== '') {
                updateMembership();
            } else {
                insertMembership();
            }
        }

        function insertMembership() {
            membershipService.saveMembership(vm.membership).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateMembership() {
            membershipService.updateMembership(vm.membershipId, vm.membership).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function convertDate(date) {
          if (date != undefined && date != null) {
            var convertedDate = new Date(date);
            return convertedDate;

          }
        }
        function close() {
            var url = "/memberships";
            location.path(url);
        }
    }
})();
