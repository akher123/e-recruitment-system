(function () {
    'use strict';
    angular.module('app').service('examTypeService', ['dataConstants', 'apiHttpService', examTypeService]);

    function examTypeService(dataConstants, apiHttpService) {
        var service = {
          getExamTypes: getExamTypes,
          getExamType: getExamType,
          saveExamType: saveExamType,
          updateExamType: updateExamType,
          deleteExamType: deleteExamType
        };

        return service;
		function getExamTypes(pageSize, pageNumber, searchString) {
			var url = dataConstants.EXAM_TYPE_URL + 'get-exam-types?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchString;
          return apiHttpService.GET(url);
        }
       
        function getExamType(examTypeId) {
            var url = dataConstants.EXAM_TYPE_URL + 'get-exam-type?examTypeId=' + examTypeId;
          return apiHttpService.GET(url);
        }

        function saveExamType(data) {
            var url = dataConstants.EXAM_TYPE_URL + 'save-exam-type';
            return apiHttpService.POST(url, data);
        }

        function updateExamType(examTypeId, data) {
            var url = dataConstants.EXAM_TYPE_URL + 'update-exam-type/' + examTypeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteExamType(examTypeId) {
            var url = dataConstants.EXAM_TYPE_URL + 'delete-exam-type/' + examTypeId;
            return apiHttpService.DELETE(url);
        }


    }
})();