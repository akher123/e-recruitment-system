(function () {
    'use strict';
    angular.module('app').service('dashboardService', ['dataConstants', 'apiHttpService', dashboardService]);

    function dashboardService(dataConstants, apiHttpService) {
        var service = {
            getDashboardData: getDashboardData,
            getCadreCircularDetails: getCadreCircularDetails,
            getNonCadreCadreCircularDetails: getNonCadreCadreCircularDetails
        };

        return service;
        function getDashboardData() {
            var url = dataConstants.DASHBOARD_URL + 'get-dashboard-data';
            return apiHttpService.GET(url); 
        }
        function getCadreCircularDetails(circularId) {
            var url = dataConstants.DASHBOARD_URL + 'get-cadre-circular-detail-information?circularId=' + circularId;
            return apiHttpService.GET(url);
        }
        function getNonCadreCadreCircularDetails(circularDetailId) {
            var url = dataConstants.DASHBOARD_URL + 'get-non-cadre-circular-detail-information?circularDetailId=' + circularDetailId;
            return apiHttpService.GET(url);
        }

    }
})();