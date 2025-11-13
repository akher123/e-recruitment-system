(function () {
    'use strict';
    angular.module('app').service('nonCadreCircularService', ['dataConstants', 'apiHttpService', nonCadreCircularService]);

    function nonCadreCircularService(dataConstants, apiHttpService) {
        var service = {
            getCirculars: getCirculars,
            getCircular: getCircular,
            saveCircular: saveCircular,
            updateCircular: updateCircular,
            deleteCircular: deleteCircular,
            getCircularReport: getCircularReport,
            uplaodFileUrl: uplaodFileUrl,
            getDownlaodFileUrl: getDownlaodFileUrl
        };

        return service;
        function getCirculars(ps, pn,qs) {
            var url = dataConstants.NONE_CADRE_CIRCULAR_URL + 'get-non-cadre-circulars?ps=' + ps + "&pn=" + pn + "&qs=" + qs;
            return apiHttpService.GET(url);
        }
        function uplaodFileUrl() {
            var url = dataConstants.Upload_FILE_URL + 'upload-file';
            return url;
        }
        function getCircular(circularId) {
            var url = dataConstants.NONE_CADRE_CIRCULAR_URL + 'get-non-cadre-circular?circularId=' + circularId;
       
            return apiHttpService.GET(url);
        }

        function saveCircular(data) {
            var url = dataConstants.NONE_CADRE_CIRCULAR_URL + 'save-non-cadre-circular';
            return apiHttpService.POST(url, data);
        }

        function updateCircular(circularId, data) {
            var url = dataConstants.NONE_CADRE_CIRCULAR_URL + 'update-non-cadre-circular/' + circularId;
            return apiHttpService.PUT(url, data);
        }

        function deleteCircular(circularId) {
            var url = dataConstants.NONE_CADRE_CIRCULAR_URL + 'delete-none-cadre-circular?circularId=' + circularId;
            return apiHttpService.DELETE(url);
        }

        function getCircularReport(circularId) {
            return dataConstants.NONE_CADRE_CIRCULAR_URL + 'non-cadre-circular-report/' + circularId;
        }

        function getDownlaodFileUrl(fileName) {
            return dataConstants.CIRCULAR_URL + 'download-file/' + fileName;
        }
    }
})();