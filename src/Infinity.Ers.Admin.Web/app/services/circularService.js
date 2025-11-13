(function () {
    'use strict';
    angular.module('app').service('circularService', ['dataConstants', 'apiHttpService', circularService]);

    function circularService(dataConstants, apiHttpService) {
        var service = {
            getCirculars: getCirculars,
            getCircular: getCircular,
            saveCircular: saveCircular,
            updateCircular: updateCircular,
            deleteCircular: deleteCircular,
            getCircularReport: getCircularReport,
            uplaodFileUrl: uplaodFileUrl,
            getDownlaodFileUrl: getDownlaodFileUrl,
            getActiveCirculars: getActiveCirculars,
            GetCircularDetailByCircular: GetCircularDetailByCircular,
            getCircularSelectModels: getCircularSelectModels,
            getCircularByCircularType: getCircularByCircularType
        };

        return service;
        function getCirculars(pageSize, pageNumber, searchText) {
            var url = dataConstants.CIRCULAR_URL + 'get-circulars?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }
        function uplaodFileUrl() {
            var url = dataConstants.Upload_FILE_URL + 'upload-file';
            return url;
        }
        function getCircular(circularId) {
            var url = dataConstants.CIRCULAR_URL + 'get-circular?circularId=' + circularId;

            return apiHttpService.GET(url);
        }

        function saveCircular(data) {
            var url = dataConstants.CIRCULAR_URL + 'save-circular';
            return apiHttpService.POST(url, data);
        }

        function updateCircular(circularId, data) {
            var url = dataConstants.CIRCULAR_URL + 'update-circular/' + circularId;
            return apiHttpService.PUT(url, data);
        }

        function deleteCircular(circularId) {
            var url = dataConstants.CIRCULAR_URL + 'delete-circular/' + circularId;
            return apiHttpService.DELETE(url);
        }

        function getCircularReport(circularId) {
            return dataConstants.CIRCULAR_URL + 'circular-report/' + circularId;
        }
        function getDownlaodFileUrl(fileName) {
            return dataConstants.CIRCULAR_URL + 'download-file/' + fileName;
        }
        function getActiveCirculars() {
            var url = dataConstants.CIRCULAR_URL + 'get-active-circulars';
            return apiHttpService.GET(url);
        }
        function GetCircularDetailByCircular(circularId) {
            var url = dataConstants.CIRCULAR_URL + 'circular-detail-select-models-by-circular?circularId=' + circularId;
            return apiHttpService.GET(url);
        }

        function getCircularSelectModels() {
            var url = dataConstants.CIRCULAR_URL + 'get-circular-select-models';
            return apiHttpService.GET(url);
        }

        function getCircularByCircularType(circularType) {
            var url = dataConstants.CIRCULAR_URL + 'get-circular-by-circular-type?circularType=' + circularType;
            return apiHttpService.GET(url);
        }
    }
})();