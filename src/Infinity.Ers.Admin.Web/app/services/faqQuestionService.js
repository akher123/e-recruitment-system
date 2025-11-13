(function () {
    'use strict';
    angular.module('app').service('faqQuestionService', ['dataConstants', 'apiHttpService', faqQuestionService]);

    function faqQuestionService(dataConstants, apiHttpService) {
        var service = {
            getFaqQuestions: getFaqQuestions,
            getFaqQuestion: getFaqQuestion,
            saveFaqQuestion: saveFaqQuestion,
            deleteFaqQuestion: deleteFaqQuestion,
            updateFaqQuestion: updateFaqQuestion
        };

        return service;
        function getFaqQuestions(pageSize, pageNumber, searchText) {
            var url = dataConstants.FAQ_QUESTION_URL + 'get-faq-questions?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getFaqQuestion(faqQuestionId) {
            var url = dataConstants.FAQ_QUESTION_URL + 'get-faq-question?faqQuestionId=' + faqQuestionId;
            return apiHttpService.GET(url);
        }

        function saveFaqQuestion(data) {
            var url = dataConstants.FAQ_QUESTION_URL + 'save-faq-question';
            return apiHttpService.POST(url, data);
        }

        function deleteFaqQuestion(faqQuestionId) {
            var url = dataConstants.FAQ_QUESTION_URL + 'delete-faq-question/' + faqQuestionId;
            return apiHttpService.DELETE(url);
        }
        function updateFaqQuestion(faqQuestionId, data) {
            var url = dataConstants.FAQ_QUESTION_URL + 'update-faq-question/' + faqQuestionId;
            return apiHttpService.PUT(url, data);
        }

    }
})();