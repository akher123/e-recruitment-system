(function () {

    'use strict';

    var controllerId = 'faqQuestionAddController';

    angular.module('app').controller(controllerId, faqQuestionAddController);
    faqQuestionAddController.$inject = ['$routeParams', 'faqQuestionService', 'notificationService', '$location'];

    function faqQuestionAddController(routeParams, faqQuestionService, notificationService, location) {
        var vm = this;
        vm.faqQuestionId = 0;
        vm.title = 'Question Add';
        vm.faqQuestion = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.faqQuestionForm = {};

        if (routeParams.faqQuestionId !== undefined && routeParams.faqQuestionId !== '') {
            vm.faqQuestionId = routeParams.faqQuestionId;
            vm.saveButtonText = 'Update';
            vm.title = 'Question Update';
        }

        Init();
        function Init() {
            faqQuestionService.getFaqQuestion(vm.faqQuestionId).then(function (data) {
                vm.faqQuestion = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            vm.faqQuestion.isActive = true;
            if (vm.faqQuestionId !== 0 && vm.faqQuestionId !== '') {
                updateFaqQuestion();
            } else {  
                insertFaqQuestion();
            }
        }

        function insertFaqQuestion() {
            faqQuestionService.saveFaqQuestion(vm.faqQuestion).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateFaqQuestion() {
            faqQuestionService.updateFaqQuestion(vm.faqQuestionId, vm.faqQuestion).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/faq-questions";
            location.path(url);
        }

    }
})();
