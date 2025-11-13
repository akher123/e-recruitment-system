(function () {

    'use strict';

    var controllerId = 'faqAnswersController';
    angular.module('app').controller(controllerId, faqAnswersController);
    faqAnswersController.$inject = ['$routeParams', 'faqAnswerService', 'notificationService', '$location'];

    function faqAnswersController($routeParams, faqAnswerService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.faqAnswers = [];
        vm.addFaqAnswer = addFaqAnswer;
        vm.updateFaqAnswer = updateFaqAnswer;
        vm.deleteFaqAnswer = deleteFaqAnswer;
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
            faqAnswerService.getFaqAnswers(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.faqAnswers = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addFaqAnswer() {
            var url = "/faq-answer-create";
            location.path(url);
        }

        function updateFaqAnswer(faqAnswer) {
            var url = location.url('/faq-answer-modify/' + faqAnswer.faqAnswerId);
            location.path(url.$$url);
        }

        function deleteFaqAnswer(faqAnswer) {
            faqAnswerService.deleteFaqAnswer(faqAnswer.faqAnswerId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/faq-answers');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
