(function () {
    'use strict';
    var controllerId = 'employeesController';
    angular.module('app').controller(controllerId, employeesController);
    employeesController.$inject = ['$routeParams', 'employeeService', 'notificationService', '$location'];
    function employeesController($routeParams, employeeService, notificationService, location) {

        var vm = this;
        vm.title = "Employee Information";
        vm.buttonText = "Add"
        vm.employee = {};
        vm.addEmployee = addEmployee;

        Init();

        function Init() {
            employeeService.getEmployeeDetail().then(function (data) {
                vm.employee = data.result;
                if (vm.employee.name != null || vm.employee.name != undefined) {
                    vm.buttonText = "Edit"
                }

            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addEmployee() {
            var url = "/employee-create";
            location.path(url);

        }

    }

})();
