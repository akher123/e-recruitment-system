(function () {
    'use strict';
    angular.module('app').service('gradeService', ['dataConstants', 'apiHttpService', gradeService]);

    function gradeService(dataConstants, apiHttpService) {
        var service = {
            getGrades: getGrades,
            getGrade: getGrade,
            saveGrade: saveGrade,
            updateGrade: updateGrade,
            deleteGrade: deleteGrade
        };

        return service;
        function getGrades(pageSize, pageNumber,searchText) {
			var url = dataConstants.GRADE_URL + 'get-grades?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getGrade(gradeId) {
            var url = dataConstants.GRADE_URL + 'get-grade?gradeId=' + gradeId;
            return apiHttpService.GET(url);
        }

        function saveGrade(data) {
            var url = dataConstants.GRADE_URL + 'save-grade';
            return apiHttpService.POST(url, data);
        }

        function updateGrade(gradeId, data) {
            var url = dataConstants.GRADE_URL + 'update-grade/' + gradeId;
            return apiHttpService.PUT(url, data);
        }

        function deleteGrade(gradeId) {
            var url = dataConstants.GRADE_URL + 'delete-grade/' + gradeId;
            return apiHttpService.DELETE(url);
        }


    }
})();