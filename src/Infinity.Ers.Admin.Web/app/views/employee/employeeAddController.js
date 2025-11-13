(function () {
    'use strict';
    var controllerId = 'employeeAddController';
    angular.module('app').controller(controllerId, employeeAddController);
    employeeAddController.$inject = ['$routeParams', 'employeeService', 'notificationService', '$location'];
    function employeeAddController($routeParams, employeeService, notificationService, $location) {
        var vm = this;
        vm.employeeId = '';
        vm.title = 'Employee Add';
        vm.employee = {};
        vm.saveButtonText = 'Save';
        vm.genders = [];
        vm.departments = [];
        vm.designations = [];
        vm.save = save;
        vm.close = Close;
        Init();
        function Init() {
            employeeService.getEmployee(vm.employeeId).then(function (data) {
                vm.employee = data.result.employee;
                if (vm.employee.name != null || vm.employee.name != undefined) {
                    vm.saveButtonText = "Update"
                }
                vm.employee.joiningDate = convertDate(vm.employee.joiningDate);
                vm.employee.dateOfBirth = convertDate(vm.employee.dateOfBirth);
                vm.genders = data.result.genders;
                vm.departments = data.result.departments;
                vm.designations = data.result.designations;
                vm.religions = data.result.religions;


            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };
        function save() {
            insertEmployee();
        }

        function insertEmployee() {
            employeeService.saveEmployee(vm.employee).then(function (data) {
                Close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

   
        function disabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        vm.dateOpen = function () {
            vm.datePopup.opened = true;
        };
        vm.datePopup = {
            opened: false
        };
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;
            }
        }
        //---------------------------------------------------------------------------
        
        vm.joiningDateOpen = function () {
            vm.joiningDatePopUp.opened = true;
        };
        vm.joiningDatePopUp = {
            opened: false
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

        //-----------------------------------------------------------------------------
        function Close() {
            var url = "/employees";
            $location.path(url);
        }
    }
})();
