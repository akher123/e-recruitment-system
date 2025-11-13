(function () {
    'use strict';
    angular.module('app').service('employeeService', ['dataConstants', 'apiHttpService', employeeService]);

    function employeeService(dataConstants, apiHttpService) {
        var service = {
            getEmployeeDetail: getEmployeeDetail,
            getEmployee: getEmployee,
            saveEmployee: saveEmployee,
          
        };

        return service;
        function getEmployeeDetail(pageSize, pageNumber, searchText) {
            var url = dataConstants.EMPLOYEE_URL + 'get-employee-detail';
            return apiHttpService.GET(url);
        }

        function getEmployee() {
            var url = dataConstants.EMPLOYEE_URL + 'get-employee';
            return apiHttpService.GET(url);
        }

        function saveEmployee(data) {
            var url = dataConstants.EMPLOYEE_URL + 'save-employee';
            return apiHttpService.POST(url, data);
        }

       
  
        //----------------------------------------------------------------------------------------------------------


    }
})();