(function () {
    'use strict';
    angular.module('app').service('examinationCenterService', ['dataConstants', 'apiHttpService', examinationCenterService]);

    function examinationCenterService(dataConstants, apiHttpService) {
        var service = {
            getExaminationCenters: getExaminationCenters,
            getExaminationCenter: getExaminationCenter,
            saveExaminationCenter: saveExaminationCenter,
            updateExaminationCenter: updateExaminationCenter,
            deleteExaminationCenter: deleteExaminationCenter
        };

        return service;
		function getExaminationCenters(pageSize, pageNumber, searchString) {
			var url = dataConstants.EXAMINATION_CENTER_URL + 'get-examination-centers?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchString;
            return apiHttpService.GET(url);
        }

        function getExaminationCenter(examinationCenterId) {
            var url = dataConstants.EXAMINATION_CENTER_URL + 'get-examination-center?examinationCenterId=' + examinationCenterId;
            return apiHttpService.GET(url);
        }

        function saveExaminationCenter(data) {
            var url = dataConstants.EXAMINATION_CENTER_URL + 'save-examination-center';
            return apiHttpService.POST(url, data);
        }

        function updateExaminationCenter(examinationCenterId, data) {
            var url = dataConstants.EXAMINATION_CENTER_URL + 'update-examination-center/' + examinationCenterId;
            return apiHttpService.PUT(url, data);
        }

        function deleteExaminationCenter(examinationCenterId) {
            var url = dataConstants.EXAMINATION_CENTER_URL + 'delete-examination-center/' + examinationCenterId;
            return apiHttpService.DELETE(url);
        }


    }
})();