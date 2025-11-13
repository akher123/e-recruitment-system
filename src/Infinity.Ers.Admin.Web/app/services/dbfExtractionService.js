(function () {
    'use strict';
    angular.module('app').service('dbfExtractionService', ['dataConstants', 'apiHttpService', dbfExtractionService]);

    function dbfExtractionService(dataConstants, apiHttpService) {
        var service = {
            getDbfExtractions: getDbfExtractions,
            downloadDbfExtractions: downloadDbfExtractions,
            downloadCircularWiseApplicants: downloadCircularWiseApplicants

        };

        return service;
        function getDbfExtractions() {
            var url = dataConstants.DATABASE_FILE_URL + 'get-dbf-extractions';
            return apiHttpService.GET(url);
        }

        function downloadDbfExtractions(id) {
            return dataConstants.DATABASE_FILE_URL + 'get-download-dbf-extractions?id=' + id;
        }
        function downloadCircularWiseApplicants(circularId, circularDetailId) {
            return dataConstants.DATABASE_FILE_URL + 'download-dbf-get-circular-wise-applicants?circularId=' + circularId + "&circularDetailId=" + circularDetailId;
        }

    }
})();