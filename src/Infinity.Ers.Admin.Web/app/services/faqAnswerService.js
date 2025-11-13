(function () {
    'use strict';
    angular.module('app').service('faqAnswerService', ['dataConstants', 'apiHttpService', faqAnswerService]);

    function faqAnswerService(dataConstants, apiHttpService) {
        var service = {
            getFaqAnswers: getFaqAnswers,
            getFaqAnswer: getFaqAnswer,
            saveFaqAnswer: saveFaqAnswer,
            deleteFaqAnswer: deleteFaqAnswer,
            updateFaqAnswer: updateFaqAnswer
        };

        return service;
        function getFaqAnswers(pageSize, pageNumber, searchText) {
            var url = dataConstants.FAQ_ANSWER_URL + 'get-faq-answers?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getFaqAnswer(faqAnswerId) {
            var url = dataConstants.FAQ_ANSWER_URL + 'get-faq-answer?faqAnswerId=' + faqAnswerId;
            return apiHttpService.GET(url);
        }

        function saveFaqAnswer(data) {
            var url = dataConstants.FAQ_ANSWER_URL + 'save-faq-answer';
            return apiHttpService.POST(url, data);
        }

        function deleteFaqAnswer(faqAnswerId) {
            var url = dataConstants.FAQ_ANSWER_URL + 'delete-faq-answer/' + faqAnswerId;
            return apiHttpService.DELETE(url);
        }
        function updateFaqAnswer(faqAnswerId, data) {
            var url = dataConstants.FAQ_ANSWER_URL + 'update-faq-answer/' + faqAnswerId;
            return apiHttpService.PUT(url, data);
        }

    }
})();