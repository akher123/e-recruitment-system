(function () {

    'use strict';

    var controllerId = 'faqQuestionsController';
    angular.module('app').controller(controllerId, faqQuestionsController);
    faqQuestionsController.$inject = ['$routeParams', 'faqQuestionService', 'notificationService', '$location'];

    function faqQuestionsController($routeParams, faqQuestionService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.faqQuestions = [];
        vm.addFaqQuestion = addFaqQuestion;
        vm.updateFaqQuestion = updateFaqQuestion;
        vm.deleteFaqQuestion = deleteFaqQuestion;
        vm.pageChanged = pageChanged;
        vm.searchText = '';
        vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            faqQuestionService.getFaqQuestions(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.faqQuestions = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addFaqQuestion() {
            var url = "/faq-question-create";
            location.path(url);
        }

        function updateFaqQuestion(faqQuestion) {
            var url = location.url('/faq-question-modify/' + faqQuestion.faqQuestionId);
            location.path(url.$$url);
        }

        function deleteFaqQuestion(faqQuestion) {
            faqQuestionService.deleteFaqQuestion(faqQuestion.faqQuestionId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/faq-questions');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
