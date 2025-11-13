(function () {
    'use strict';
    angular.module('app').service('dashboardService', ['dataConstants', 'apiHttpService', dashboardService]);

     function dashboardService(dataConstants, apiHttpService) {
        var service = {
            getDashboardData: getDashboardData
        };

        return service;
        function getDashboardData() {
            var url = dataConstants.DASHBOARD_URL + 'get-dashboard-data';
            return apiHttpService.GET(url);
        }
    }
})();