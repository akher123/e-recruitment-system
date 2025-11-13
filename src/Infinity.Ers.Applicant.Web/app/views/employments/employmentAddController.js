(function () {

    'use strict';

    var controllerId = 'employmentAddController';

    angular.module('app').controller(controllerId, employmentAddController);
    employmentAddController.$inject = ['$routeParams', 'employmentService', 'notificationService', '$location'];

    function employmentAddController(routeParams, employmentService, notificationService, location) {
        var vm = this;
        vm.employmentId = 0;
        vm.title = 'Employment Add';
        vm.employment = {};
        vm.employmentTypes = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;

        vm.isContinue = isContinue;
        vm.employmentForm = {};
        //----------------Joining Date-------------------------------
        vm.joiningDateOpen = function () {
            vm.joiningDatePopUp.opened = true;
        };
        vm.joiningDatePopUp = {
            opened: false
        };
        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1,
            formatYear: 'yy'
        };
        vm.joiningDateOptions = {
            dateDisabled: joiningDateDisabled,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(1970, 1, 1),
            startingDay: 1
        };
        function joiningDateDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        //----------------Resignation Date-------------------------------
        vm.resignDateOpen = function () {
            vm.resignDatePopUp.opened = true;
        };
        vm.resignDatePopUp = {
            opened: false
        };
        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1,
            formatYear: 'yy'
        };
        vm.resignDateOptions = {
            dateDisabled: resignDateDisabled,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(1970, 1, 1),
            startingDay: 1
        };
        function resignDateDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        //-------------------------------------------------------------
        if (routeParams.employmentId !== undefined && routeParams.employmentId !== '') {
            vm.employmentId = routeParams.employmentId;
            vm.saveButtonText = 'Update';
            vm.title = 'Employment Update';
        }

        Init();
        function Init() {
            employmentService.getEmployment(vm.employmentId).then(function (data) {
                vm.employment = data.result.employment;
                vm.employmentTypes = data.result.employmentTypes;
                vm.employment.formDate = convertDate(vm.employment.formDate);
                vm.employment.toDate = convertDate(vm.employment.toDate);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.employmentId !== 0 && vm.employmentId !== '') {
                updateEmployment();
            } else {
                insertEmployment();
            }
        }

        function insertEmployment() {
            employmentService.saveEmployment(vm.employment).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateEmployment() {
            employmentService.updateEmployment(vm.employmentId, vm.employment).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/employments";
            location.path(url);
        }
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;

            }
        }

        function isContinue() {
            if (vm.employment.isContinue) {
                vm.employment.toDate = null;
            } else {
                vm.employment.toDate = new Date();
            }
        }
    }
})();
