(function () {
    'use strict';
    angular.module('app').service('applicantService', ['dataConstants', 'apiHttpService', applicantService]);

    function applicantService(dataConstants, apiHttpService) {
        var service = {
            getApplicant: getApplicant,
            saveApplicant: saveApplicant,
            updateApplicant: updateApplicant,
            getApplicantDetail: getApplicantDetail,
            getUpazilaByDistrict: getUpazilaByDistrict,
            getSignature: getSignature,
            getPicture: getPicture,
            uplaodSignatureUrl: uplaodSignatureUrl,
            uplaodPictureUrl: uplaodPictureUrl,
            getResume: getResume,
            downloadResume: downloadResume,
            getResults: getResults,
            getCadreResults: getCadreResults,
            getFaqQuestions: getFaqQuestions,
            getFaqAnswerByQuestion: getFaqAnswerByQuestion
    
        };

        return service;

        function getApplicantDetail() {
            var url = dataConstants.APPLICANT_URL + 'get-applicant-detail';
            return apiHttpService.GET(url);
        }     

        function getUpazilaByDistrict(districtId) {
            var url = dataConstants.APPLICANT_URL + 'get-upazila-upazilas/' + districtId;
            return apiHttpService.GET(url);
        }


        function getApplicant() {
            var url = dataConstants.APPLICANT_URL + 'get-applicant';
            return apiHttpService.GET(url);
        }

        function saveApplicant(data) {
            var url = dataConstants.APPLICANT_URL + 'save-applicant';
            return apiHttpService.POST(url, data);
        }

        function updateApplicant(applicantId, data) {
            var url = dataConstants.APPLICANT_URL + 'update-applicant/' + applicantId;
            return apiHttpService.PUT(url, data);
        }

        function getSignature() {
            var url = dataConstants.APPLICANT_URL + 'get-signature';
            return apiHttpService.GET(url);
        }
        function getPicture() {
            var url = dataConstants.APPLICANT_URL + 'get-picture';
            return apiHttpService.GET(url);
        }
        

        function uplaodSignatureUrl() {
            var url = dataConstants.APPLICANT_URL + 'upload-signature';
            return url;
        }
        function uplaodPictureUrl() {
            var url = dataConstants.APPLICANT_URL + 'upload-picture';
            return url;
        }

        function getResume() {
            var url = dataConstants.APPLICANT_URL + 'get-resume';
            return apiHttpService.GET(url);
        }

        function downloadResume() {
           return dataConstants.APPLICANT_URL + 'download-resume';
        }

        function getResults() {
            var url = dataConstants.APPLICANT_URL + 'get-results';
            return apiHttpService.GET(url);
        }

        function getCadreResults() {
            var url = dataConstants.APPLICANT_URL + 'get-cadre-results';
            return apiHttpService.GET(url);
        }

        function getFaqQuestions() {
            var url = dataConstants.APPLICANT_URL + 'get-faqs';
            return apiHttpService.GET(url);
        }

        function getFaqAnswerByQuestion(faqQuestionId) {
            var url = dataConstants.APPLICANT_URL + 'get-answer-by-question?faqQuestionId='+faqQuestionId;
            return apiHttpService.GET(url);
        }
    }
})();