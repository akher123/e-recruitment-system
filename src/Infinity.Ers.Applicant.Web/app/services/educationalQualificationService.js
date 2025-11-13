(function () {
    'use strict';
    angular.module('app').service('educationalQualificationService', ['dataConstants', 'apiHttpService', educationalQualificationService]);

    function educationalQualificationService(dataConstants, apiHttpService) {
        var service = {
            getEducationQualifications: getEducationQualifications,
            getEducationQualification: getEducationQualification,
            saveEducationQualification: saveEducationQualification,
            updateEducationQualification: updateEducationQualification,
            deleteEducationQualification: deleteEducationQualification,
            getExaminationsByExamCategory: getExaminationsByExamCategory,
            getSubjectsByExamination: getSubjectsByExamination
        };

        return service;
        function getEducationQualifications() {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'get-educational-qualifications';
            return apiHttpService.GET(url);
        }

        function getEducationQualification(educationQualificationId) {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'get-educational-qualification?educationQualificationId=' + educationQualificationId;
            return apiHttpService.GET(url);
        }

        function saveEducationQualification(data) {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'save-educational-qualification';
            return apiHttpService.POST(url, data);
        }

        function updateEducationQualification(educationQualificationId, data) {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'update-educational-qualification/' + educationQualificationId;
            return apiHttpService.PUT(url, data);
        }

        function deleteEducationQualification(educationQualificationId) {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'delete-educational-qualification/' + educationQualificationId;
            return apiHttpService.DELETE(url);
        }

        function getExaminationsByExamCategory(examCategoryId) {

            
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'get-examination-select-models/' + examCategoryId;
            return apiHttpService.GET(url);
        }

        function getSubjectsByExamination(examinationId) {
            var url = dataConstants.EDUCATIONAL_QUALIFICATION_URL + 'get-subject-select-models/' + examinationId;
            return apiHttpService.GET(url);
        }


    }
})();